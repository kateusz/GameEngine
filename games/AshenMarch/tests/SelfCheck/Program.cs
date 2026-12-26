using AshenMarch.assets.scripts;

// One runnable check for bag equip numbers and click-target selection.
//   dotnet run --project games/AshenMarch/tests/SelfCheck
MarchRules.Verify();
Console.WriteLine("AshenMarch rules: weapon/armor deltas, bag fill, click pick — ok");
