using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using AdminPortal.Core.Entities;

namespace AdminPortal.API.Services
{
    public class CustomerReport : IDocument
    {
        private readonly List<Customer> _customers;

        public CustomerReport(List<Customer> customers)
        {
            _customers = customers;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Content().Column(col =>
                {
                    col.Item().Text("Customer Report").Bold().FontSize(18);

                    foreach (var c in _customers)
                        col.Item().Text($"{c.Name} - {c.Email}");
                });
            });
        }
    }
}
