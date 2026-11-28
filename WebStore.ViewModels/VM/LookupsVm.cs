namespace WebStore.ViewModels.VM;

public sealed record LookupOptionVm(int Id, string Label);

public sealed record LookupsVm(
    IReadOnlyList<LookupOptionVm> Categories,
    IReadOnlyList<LookupOptionVm> Suppliers,
    IReadOnlyList<LookupOptionVm> Customers);
