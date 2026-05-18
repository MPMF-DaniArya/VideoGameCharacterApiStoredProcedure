//using QuestPDF.Fluent;
//using QuestPDF.Helpers;
//using QuestPDF.Infrastructure;
//using VideoGameCharacterApi.Data;
//using VideoGameCharacterApi.Dtos;
//using VideoGameCharacterApi.Models;

//namespace VideoGameCharacterApi.Services
//{
//    public class ReportService(AppDbContext context)
//    {
//        public byte[] GenerateCharacterReport(List<CharacterAllResponse> characters)
//        {
//            var document = Document.Create(container =>
//            {
//                container.Page(page =>
//                {
//                    page.Size(PageSizes.A4);
//                    page.Margin(1, Unit.Centimetre);
//                    page.PageColor(Colors.White);
//                    page.DefaultTextStyle(x => x.FontSize(10));

//                    // Header
//                    page.Header().Text("Video Game Characters Report")
//                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Darken4).AlignCenter();

//                    // Konten Tabel
//                    page.Content().PaddingVertical(10).Table(table =>
//                    {
//                        // Definisi Kolom
//                        table.ColumnsDefinition(columns =>
//                        {
//                            columns.ConstantColumn(30); // No
//                            columns.RelativeColumn();   // Nama
//                            columns.RelativeColumn();   // Game
//                            columns.RelativeColumn();   // Role
//                        });

//                        // Header Tabel
//                        table.Header(header =>
//                        {
//                            header.Cell().Element(CellStyle).Text("No");
//                            header.Cell().Element(CellStyle).Text("Name");
//                            header.Cell().Element(CellStyle).Text("Game");
//                            header.Cell().Element(CellStyle).Text("Role");

//                            static IContainer CellStyle(IContainer container)
//                            {
//                                return container.DefaultTextStyle(x => x.SemiBold())
//                                                .PaddingVertical(5)
//                                                .BorderBottom(1)
//                                                .BorderColor(Colors.Black);
//                            }
//                        });

//                        // Baris Data
//                        for (int i = 0; i < characters.Count; i++)
//                        {
//                            var charData = characters[i];
//                            table.Cell().Element(Padding).Text((i + 1).ToString());
//                            table.Cell().Element(Padding).Text(charData.Name);
//                            table.Cell().Element(Padding).Text(charData.Game);
//                            table.Cell().Element(Padding).Text(charData.Role);

//                            static IContainer Padding(IContainer container) => container.PaddingVertical(5);
//                        }
//                    });

//                    // Footer
//                    page.Footer().AlignCenter().Text(x =>
//                    {
//                        x.Span("Page ");
//                        x.CurrentPageNumber();
//                    });
//                });
//            });

//            return document.GeneratePdf();
//        }
//    }
//}
