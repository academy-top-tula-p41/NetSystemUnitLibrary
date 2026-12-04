using UnitLibrary;
using System.Reflection;
using System.Runtime.Loader;

var infantry = new Infantry();
var archer = new Archer();

//infantry.Attack(archer);

var unitsAssemblyContext = new AssemblyLoadContext("UnitAdvanceLibrary", true);
unitsAssemblyContext.Unloading += (_) => Console.WriteLine("Library Unloading");



var unitsAssemblyPath = Path.Combine(Directory.GetCurrentDirectory(), "UnitAdvanceLibrary.dll");

var unitsAssembly = unitsAssemblyContext.LoadFromAssemblyPath(unitsAssemblyPath);

var unitsAdvance = unitsAssembly.GetTypes();

foreach (var unit in unitsAdvance)
{
    Unit unitInstance = (Unit)Activator.CreateInstance(unit);
    unitInstance.Attack(infantry);
}

unitsAssemblyContext.Unload();

void DynamicLoading()
{
    var unitAdvancedLibraryAssembly = Assembly.LoadFrom("UnitAdvanceLibrary.dll");

    var unitsAdvance = unitAdvancedLibraryAssembly.GetTypes();

    foreach (var unit in unitsAdvance)
    {
        Unit unitInstance = (Unit)Activator.CreateInstance(unit);
        unitInstance.Attack(infantry);
    }
}