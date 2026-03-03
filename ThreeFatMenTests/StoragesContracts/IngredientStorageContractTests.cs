using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenDatabase.Implementations;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenTests.StoragesContracts;

[TestFixture]
internal class IngredientStorageContractTests : BaseStorageContractTest
{
    private IngredientStorage _ingredientStorage;

    [SetUp]
    public void SetUp()
    {
        _ingredientStorage = new IngredientStorage(DbContext);
    }

    [TearDown]
    public void TearDown()
    {
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"LunchIngredients\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Ingredients\" CASCADE;");
    }

    [Test]
    public void Try_GetList_WhenHaveRecords_Test()
    {
        var ingredient = InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            name: "Свекла",
            unitOfMeasure: "кг",
            currentStock: 50.5m,
            costPerUnit: 45.0m);

        InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            name: "Картофель",
            unitOfMeasure: "кг",
            currentStock: 120.0m,
            costPerUnit: 30.0m);

        InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            name: "Морковь",
            unitOfMeasure: "кг",
            currentStock: 45.0m,
            costPerUnit: 40.0m);

        var list = _ingredientStorage.GetList();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(3));
        AssertElement(list.First(x => x.Id == ingredient.Id), ingredient);
    }

    [Test]
    public void Try_GetList_WhenNoRecords_Test()
    {
        var list = _ingredientStorage.GetList();
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetLowStockList_Test()
    {
        InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            name: "Свекла",
            currentStock: 5.5m);

        InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            name: "Картофель",
            currentStock: 120.0m);

        InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            name: "Морковь",
            currentStock: 8.0m);

        var lowStockList = _ingredientStorage.GetLowStockList(10.0m);

        Assert.That(lowStockList, Is.Not.Null);
        Assert.That(lowStockList, Has.Count.EqualTo(2));
        Assert.That(lowStockList.All(x => x.CurrentStock < 10.0m), Is.True);
    }

    [Test]
    public void Try_GetElementById_WhenHaveRecord_Test()
    {
        var ingredient = InsertIngredientToDatabaseAndReturn(Guid.NewGuid().ToString());
        var result = _ingredientStorage.GetElementById(ingredient.Id);
        AssertElement(result, ingredient);
    }

    [Test]
    public void Try_GetElementById_WhenNoRecord_Test()
    {
        InsertIngredientToDatabaseAndReturn(Guid.NewGuid().ToString());
        Assert.That(() => _ingredientStorage.GetElementById(Guid.NewGuid().ToString()), Is.Null);
    }

    [Test]
    public void Try_GetElementByName_WhenHaveRecord_Test()
    {
        var ingredient = InsertIngredientToDatabaseAndReturn(Guid.NewGuid().ToString(), name: "УникальныйИнгредиент");
        var result = _ingredientStorage.GetElementByName(ingredient.Name);
        AssertElement(result, ingredient);
    }

    [Test]
    public void Try_GetElementByName_WhenNoRecord_Test()
    {
        InsertIngredientToDatabaseAndReturn(Guid.NewGuid().ToString());
        Assert.That(() => _ingredientStorage.GetElementByName("Несуществующий"), Is.Null);
    }

    [Test]
    public void Try_AddElement_Test()
    {
        var ingredient = CreateModel(
            Guid.NewGuid().ToString(),
            "Новый ингредиент",
            "кг",
            100.0m,
            50.0m);

        _ingredientStorage.AddElement(ingredient);
        AssertElement(GetIngredientFromDatabase(ingredient.Id), ingredient);
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameId_Test()
    {
        var ingredient = CreateModel(Guid.NewGuid().ToString());
        InsertIngredientToDatabaseAndReturn(ingredient.Id);

        Assert.That(() => _ingredientStorage.AddElement(ingredient),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameName_Test()
    {
        var ingredient = CreateModel(Guid.NewGuid().ToString(), name: "УникальноеИмя");
        InsertIngredientToDatabaseAndReturn(Guid.NewGuid().ToString(), name: ingredient.Name);

        Assert.That(() => _ingredientStorage.AddElement(ingredient),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_UpdateElement_Test()
    {
        var ingredientId = Guid.NewGuid().ToString();
        var original = InsertIngredientToDatabaseAndReturn(
            ingredientId,
            name: "Старое имя",
            currentStock: 50.0m);

        var updatedModel = CreateModel(
            ingredientId,
            "Новое имя",
            "л",
            75.5m,
            55.0m);

        _ingredientStorage.UpdateElement(updatedModel);

        var updatedEntity = GetIngredientFromDatabase(ingredientId);
        Assert.That(updatedEntity, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(updatedEntity!.Name, Is.EqualTo(updatedModel.Name));
            Assert.That(updatedEntity.UnitOfMeasure, Is.EqualTo(updatedModel.UnitOfMeasure));
            Assert.That(updatedEntity.CurrentStock, Is.EqualTo(updatedModel.CurrentStock));
            Assert.That(updatedEntity.CostPerUnit, Is.EqualTo(updatedModel.CostPerUnit));
        });
    }

    [Test]
    public void Try_UpdateElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _ingredientStorage.UpdateElement(CreateModel(Guid.NewGuid().ToString())),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void Try_UpdateElement_WhenHaveRecordWithSameName_Test()
    {
        var ingredientId = Guid.NewGuid().ToString();
        var existingNameId = Guid.NewGuid().ToString();
        var duplicateName = "ДублирующеесяИмя";

        InsertIngredientToDatabaseAndReturn(
            ingredientId,
            name: "Оригинальное имя");

        InsertIngredientToDatabaseAndReturn(
            existingNameId,
            name: duplicateName);

        var updateModel = CreateModel(
            ingredientId,
            duplicateName,
            "кг",
            100.0m,
            50.0m);

        Assert.That(() => _ingredientStorage.UpdateElement(updateModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_DeleteElement_Test()
    {
        var ingredient = InsertIngredientToDatabaseAndReturn(Guid.NewGuid().ToString());

        _ingredientStorage.DeleteElement(ingredient.Id);
        var element = GetIngredientFromDatabase(ingredient.Id);
        Assert.That(element, Is.Null);
    }

    [Test]
    public void Try_DeleteElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _ingredientStorage.DeleteElement(Guid.NewGuid().ToString()),
            Throws.TypeOf<ElementNotFoundException>());
    }

    private Ingredient InsertIngredientToDatabaseAndReturn(
        string id,
        string name = "Тестовый ингредиент",
        string unitOfMeasure = "кг",
        decimal currentStock = 100.0m,
        decimal costPerUnit = 50.0m)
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

    private static void AssertElement(IngredientDataModel? actual, Ingredient expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.Name, Is.EqualTo(expected.Name));
            Assert.That(actual.UnitOfMeasure, Is.EqualTo(expected.UnitOfMeasure));
            Assert.That(actual.CurrentStock, Is.EqualTo(expected.CurrentStock));
            Assert.That(actual.CostPerUnit, Is.EqualTo(expected.CostPerUnit));
        });
    }

    private static void AssertElement(Ingredient? actual, IngredientDataModel expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.Name, Is.EqualTo(expected.Name));
            Assert.That(actual.UnitOfMeasure, Is.EqualTo(expected.UnitOfMeasure));
            Assert.That(actual.CurrentStock, Is.EqualTo(expected.CurrentStock));
            Assert.That(actual.CostPerUnit, Is.EqualTo(expected.CostPerUnit));
        });
    }

    private static IngredientDataModel CreateModel(
        string id,
        string name = "Тестовый ингредиент",
        string unitOfMeasure = "кг",
        decimal currentStock = 100.0m,
        decimal costPerUnit = 50.0m) =>
        new(id, name, unitOfMeasure, currentStock, costPerUnit);

    private Ingredient? GetIngredientFromDatabase(string id) =>
        DbContext.Ingredients.FirstOrDefault(x => x.Id == id);
}