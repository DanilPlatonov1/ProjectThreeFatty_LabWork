using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenDatabase.Implementations;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenTests.StoragesContracts;

[TestFixture]
internal class LunchStorageContractTests : BaseStorageContractTest
{
    private LunchStorage _lunchStorage;
    private Ingredient _ingredient1;
    private Ingredient _ingredient2;

    [SetUp]
    public void SetUp()
    {
        _lunchStorage = new LunchStorage(DbContext);

        _ingredient1 = InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Ингредиент 1",
            "кг",
            100,
            50);

        _ingredient2 = InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Ингредиент 2",
            "кг",
            100,
            30);
    }

    [TearDown]
    public void TearDown()
    {
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"LunchIngredients\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Lunches\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Ingredients\" CASCADE;");
    }

    [Test]
    public void Try_GetList_WhenHaveRecords_Test()
    {
        var lunch = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Борщ",
            "Наваристый борщ",
            350,
            true,
            new List<(string ingredientId, decimal quantity)>
            {
                (_ingredient1.Id, 0.2m),
                (_ingredient2.Id, 0.1m)
            });

        InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Солянка",
            "Мясная солянка",
            400,
            true);

        InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Щи",
            "Щи из свежей капусты",
            320,
            true);

        var list = _lunchStorage.GetList(true);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(3));
        AssertElement(list.First(x => x.Id == lunch.Id), lunch);
    }

    [Test]
    public void Try_GetList_WhenNoRecords_Test()
    {
        var list = _lunchStorage.GetList(true);
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetList_OnlyActive_Test()
    {
        InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Активный обед 1",
            "Описание",
            350,
            true);

        InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Активный обед 2",
            "Описание",
            400,
            true);

        InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Неактивный обед",
            "Описание",
            320,
            false);

        var activeList = _lunchStorage.GetList(true);
        var allList = _lunchStorage.GetList(false);

        Assert.That(activeList, Has.Count.EqualTo(2));
        Assert.That(allList, Has.Count.EqualTo(3));
        Assert.That(activeList.All(x => x.IsActive), Is.True);
    }

    [Test]
    public void Try_GetByIngredient_Test()
    {
        var lunch1 = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Обед с ингредиентом 1",
            "Описание",
            350,
            true,
            new List<(string ingredientId, decimal quantity)>
            {
                (_ingredient1.Id, 0.2m)
            });

        var lunch2 = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Обед с обоими ингредиентами",
            "Описание",
            400,
            true,
            new List<(string ingredientId, decimal quantity)>
            {
                (_ingredient1.Id, 0.2m),
                (_ingredient2.Id, 0.1m)
            });

        InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Обед без ингредиента 1",
            "Описание",
            320,
            true,
            new List<(string ingredientId, decimal quantity)>
            {
                (_ingredient2.Id, 0.15m)
            });

        var list = _lunchStorage.GetByIngredient(_ingredient1.Id);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(2));
        Assert.That(list.Any(x => x.Id == lunch1.Id), Is.True);
        Assert.That(list.Any(x => x.Id == lunch2.Id), Is.True);
    }

    [Test]
    public void Try_GetElementById_WhenHaveRecord_Test()
    {
        var lunch = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Борщ",
            "Описание",
            350,
            true,
            new List<(string ingredientId, decimal quantity)>
            {
                (_ingredient1.Id, 0.2m)
            });

        var result = _lunchStorage.GetElementById(lunch.Id);
        AssertElement(result, lunch);
    }

    [Test]
    public void Try_GetElementById_WhenNoRecord_Test()
    {
        InsertLunchToDatabaseAndReturn(Guid.NewGuid().ToString(), "Борщ");
        Assert.That(() => _lunchStorage.GetElementById(Guid.NewGuid().ToString()), Is.Null);
    }

    [Test]
    public void Try_GetElementByName_WhenHaveRecord_Test()
    {
        var lunch = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Уникальное название обеда",
            "Описание",
            350,
            true);

        var result = _lunchStorage.GetElementByName(lunch.Name);
        AssertElement(result, lunch);
    }

    [Test]
    public void Try_GetElementByName_WhenNoRecord_Test()
    {
        InsertLunchToDatabaseAndReturn(Guid.NewGuid().ToString(), "Борщ");
        Assert.That(() => _lunchStorage.GetElementByName("Несуществующий обед"), Is.Null);
    }

    [Test]
    public void Try_AddElement_Test()
    {
        var lunchModel = CreateModel(
            Guid.NewGuid().ToString(),
            "Новый обед",
            "Описание нового обеда",
            380,
            true,
            new List<LunchIngredientDataModel>
            {
                new(Guid.NewGuid().ToString(), _ingredient1.Id, 0.2m),
                new(Guid.NewGuid().ToString(), _ingredient2.Id, 0.15m)
            });

        _lunchStorage.AddElement(lunchModel);

        var addedLunch = GetLunchFromDatabase(lunchModel.Id);
        Assert.That(addedLunch, Is.Not.Null);
        Assert.That(addedLunch!.Name, Is.EqualTo(lunchModel.Name));
        Assert.That(addedLunch.Description, Is.EqualTo(lunchModel.Description));
        Assert.That(addedLunch.BasePrice, Is.EqualTo(lunchModel.BasePrice));
        Assert.That(addedLunch.IsActive, Is.EqualTo(lunchModel.IsActive));

        var ingredients = DbContext.LunchIngredients
            .Where(x => x.LunchId == lunchModel.Id)
            .ToList();
        Assert.That(ingredients, Has.Count.EqualTo(2));
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameId_Test()
    {
        var lunchModel = CreateModel(Guid.NewGuid().ToString(), "Борщ");
        InsertLunchToDatabaseAndReturn(lunchModel.Id, lunchModel.Name);

        Assert.That(() => _lunchStorage.AddElement(lunchModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameName_Test()
    {
        var name = "Уникальное имя обеда";
        var lunchModel = CreateModel(Guid.NewGuid().ToString(), name);
        InsertLunchToDatabaseAndReturn(Guid.NewGuid().ToString(), name);

        Assert.That(() => _lunchStorage.AddElement(lunchModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_UpdateElement_Test()
    {
        var lunchId = Guid.NewGuid().ToString();
        var originalLunch = InsertLunchToDatabaseAndReturn(
            lunchId,
            "Старое название",
            "Старое описание",
            300,
            true,
            new List<(string ingredientId, decimal quantity)>
            {
                (_ingredient1.Id, 0.2m)
            });

        var updatedModel = CreateModel(
            lunchId,
            "Новое название",
            "Новое описание",
            350,
            true,
            new List<LunchIngredientDataModel>
            {
                new(Guid.NewGuid().ToString(), _ingredient1.Id, 0.25m),
                new(Guid.NewGuid().ToString(), _ingredient2.Id, 0.1m)
            });

        _lunchStorage.UpdateElement(updatedModel);

        var updatedLunch = GetLunchFromDatabase(lunchId);
        Assert.That(updatedLunch, Is.Not.Null);
        Assert.That(updatedLunch!.Name, Is.EqualTo(updatedModel.Name));
        Assert.That(updatedLunch.Description, Is.EqualTo(updatedModel.Description));
        Assert.That(updatedLunch.BasePrice, Is.EqualTo(updatedModel.BasePrice));

        var ingredients = DbContext.LunchIngredients
            .Where(x => x.LunchId == lunchId)
            .ToList();
        Assert.That(ingredients, Has.Count.EqualTo(2));
    }

    [Test]
    public void Try_UpdateElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _lunchStorage.UpdateElement(CreateModel(Guid.NewGuid().ToString(), "Борщ")),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void Try_UpdateElement_WhenHaveRecordWithSameName_Test()
    {
        var lunchId = Guid.NewGuid().ToString();
        var existingNameId = Guid.NewGuid().ToString();
        var duplicateName = "Дублирующееся название";

        InsertLunchToDatabaseAndReturn(lunchId, "Оригинальное название");
        InsertLunchToDatabaseAndReturn(existingNameId, duplicateName);

        var updateModel = CreateModel(lunchId, duplicateName);

        Assert.That(() => _lunchStorage.UpdateElement(updateModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_DeleteElement_Test()
    {
        var lunch = InsertLunchToDatabaseAndReturn(Guid.NewGuid().ToString(), "Обед для удаления");

        _lunchStorage.DeleteElement(lunch.Id);
        var element = GetLunchFromDatabase(lunch.Id);
        Assert.That(element, Is.Null);
    }

    [Test]
    public void Try_DeleteElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _lunchStorage.DeleteElement(Guid.NewGuid().ToString()),
            Throws.TypeOf<ElementNotFoundException>());
    }

    private Ingredient InsertIngredientToDatabaseAndReturn(
        string id,
        string name,
        string unitOfMeasure,
        decimal currentStock,
        decimal costPerUnit)
    {
        var ingredient = new Ingredient
        {
            Id = id,
            Name = name,
            UnitOfMeasure = unitOfMeasure,
            CurrentStock = currentStock,
            CostPerUnit = costPerUnit
        };
        DbContext.Ingredients.Add(ingredient);
        DbContext.SaveChanges();
        return ingredient;
    }

    private Lunch InsertLunchToDatabaseAndReturn(
        string id,
        string name,
        string description = "",
        decimal basePrice = 350,
        bool isActive = true,
        List<(string ingredientId, decimal quantity)>? ingredients = null)
    {
        var lunch = new Lunch
        {
            Id = id,
            Name = name,
            Description = description,
            BasePrice = basePrice,
            IsActive = isActive
        };
        DbContext.Lunches.Add(lunch);
        DbContext.SaveChanges();

        if (ingredients != null)
        {
            foreach (var ing in ingredients)
            {
                DbContext.LunchIngredients.Add(new LunchIngredient
                {
                    LunchId = id,
                    IngredientId = ing.ingredientId,
                    QuantityRequired = ing.quantity
                });
            }
            DbContext.SaveChanges();
        }

        return lunch;
    }

    private static void AssertElement(LunchDataModel? actual, Lunch expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.Name, Is.EqualTo(expected.Name));
            Assert.That(actual.Description, Is.EqualTo(expected.Description));
            Assert.That(actual.BasePrice, Is.EqualTo(expected.BasePrice));
            Assert.That(actual.IsActive, Is.EqualTo(expected.IsActive));
        });
    }

    private static LunchDataModel CreateModel(
        string id,
        string name,
        string description = "",
        decimal basePrice = 350,
        bool isActive = true,
        List<LunchIngredientDataModel>? ingredients = null)
    {
        ingredients ??= new List<LunchIngredientDataModel>();
        return new LunchDataModel(id, name, description, basePrice, isActive, ingredients);
    }

    private Lunch? GetLunchFromDatabase(string id) =>
        DbContext.Lunches.FirstOrDefault(x => x.Id == id);
}