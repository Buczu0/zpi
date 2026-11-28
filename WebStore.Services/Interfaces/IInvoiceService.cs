using System.Linq.Expressions;
using WebStore.Model.DataModels;
using WebStore.ViewModels.VM;

namespace WebStore.Services.Interfaces;

public interface IInvoiceService
{
    InvoiceVm AddOrUpdateInvoice(AddOrUpdateInvoiceVm model);
    void ArchiveInvoice(int id);
    InvoiceVm? GetInvoice(Expression<Func<Invoice, bool>> filter);
    IReadOnlyList<InvoiceVm> GetInvoices(Expression<Func<Invoice, bool>>? filter = null);
}
