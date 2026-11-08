using Microsoft.VisualStudio.TestTools.UnitTesting;
using PAW.Tasks;

namespace PAW.Tasks.Tests;

// DoNotParallelize: todas las pruebas usan Console.SetOut (la consola es compartida),
// así que deben correr una por una para no mezclar la salida entre pruebas.
[TestClass]
[DoNotParallelize]
public class SyncTests
{
    private StringWriter _output = null!;
    private TextWriter _originalOutput = null!;

    // Antes de cada prueba: redirigimos la consola a un StringWriter para poder leer lo que se imprimió
    [TestInitialize]
    public void Setup()
    {
        _originalOutput = Console.Out;
        _output = new StringWriter();
        Console.SetOut(_output);
    }

    // Después de cada prueba: devolvemos la consola a la normalidad
    [TestCleanup]
    public void Cleanup()
    {
        Console.SetOut(_originalOutput);
        _output.Dispose();
    }

    private string[] GetLines() =>
        _output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    // ---------------- Execute ----------------

    [TestMethod]
    public async Task Execute_WithThreeSeconds_PrintsThreeLines()
    {
        // Arrange
        int secs = 3;
        string id = "T1";

        // Act
        await Sync.Execute(secs, id);

        // Assert
        var lines = GetLines();
        Assert.AreEqual(3, lines.Length);
        Assert.AreEqual("T1 - Second 1", lines[0]);
        Assert.AreEqual("T1 - Second 2", lines[1]);
        Assert.AreEqual("T1 - Second 3", lines[2]);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(5)]
    [DataRow(10)]
    public async Task Execute_PrintsOneLinePerSecond(int secs)
    {
        await Sync.Execute(secs, "X");

        Assert.AreEqual(secs, GetLines().Length);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-5)]
    public async Task Execute_WithZeroOrNegative_PrintsNothing(int secs)
    {
        await Sync.Execute(secs, "T1");

        Assert.AreEqual(string.Empty, _output.ToString());
    }

    [TestMethod]
    public async Task Execute_UsesIdentifierInEveryLine()
    {
        await Sync.Execute(4, "Tarea-A");

        foreach (var line in GetLines())
            StringAssert.StartsWith(line, "Tarea-A - Second ");
    }

    // ---------------- ExecuteEval ----------------

    [TestMethod]
    public async Task ExecuteEval_WithSmallValue_PrintsOnlyFirstLine()
    {
        // Solo imprime cuando i es múltiplo de 100,000,000; con 5 iteraciones solo i = 0 cumple
        await Sync.ExecuteEval(5m, "E1");

        var lines = GetLines();
        Assert.AreEqual(1, lines.Length);
        Assert.AreEqual("E1 - Second 1", lines[0]);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task ExecuteEval_WithZeroOrNegative_PrintsNothing(int secs)
    {
        await Sync.ExecuteEval(secs, "E1");

        Assert.AreEqual(string.Empty, _output.ToString());
    }

    [TestMethod]
    public async Task ExecuteEval_WithDecimalFraction_StillRunsFirstIteration()
    {
        // 0.5 > 0, así que entra una vez al for (i = 0) e imprime
        await Sync.ExecuteEval(0.5m, "E2");

        Assert.AreEqual(1, GetLines().Length);
    }

    // ---------------- ExecuteItems ----------------

    [TestMethod]
    public async Task ExecuteItems_WithThreeSeconds_ReturnsThreeItems()
    {
        var result = (await Sync.ExecuteItems(3, "I1")).ToList();

        Assert.AreEqual(3, result.Count);
        CollectionAssert.AreEqual(
            new[] { "I1 - Second 1", "I1 - Second 2", "I1 - Second 3" },
            result);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-3)]
    public async Task ExecuteItems_WithZeroOrNegative_ReturnsEmptyList(int secs)
    {
        var result = await Sync.ExecuteItems(secs, "I1");

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public async Task ExecuteItems_DoesNotWriteToConsole()
    {
        await Sync.ExecuteItems(5, "I1");

        Assert.AreEqual(string.Empty, _output.ToString());
    }
}