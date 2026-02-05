// table creation code somewhere...
row3.Cells[1].MergeDown = 3;

// after all the table creation code
Cell cellB3 = row3.Cells[1];
MigraDocHelper.MergedCellHeightFix(document => PageAndStyleConfig(document), cellB3);

// Your document must be configured with exactly the same config that you pass to the fix.
private void PageAndStyleConfig(Document document)
{
    var section = document.LastSection;
    var pageSetup = new PageSetup
    {
        PageFormat = PageFormat.A4,
        SectionStart = BreakType.BreakNextPage,
        Orientation = Orientation.Landscape,
        PageWidth = "29.7cm",
        PageHeight = "21cm",
        TopMargin = Unit.FromMillimeter(6),
        BottomMargin = Unit.FromMillimeter(6),
        LeftMargin = Unit.FromMillimeter(10),
        RightMargin = Unit.FromMillimeter(10),
        HeaderDistance = Unit.FromMillimeter(0),
        FooterDistance = Unit.FromMillimeter(0),
        OddAndEvenPagesHeaderFooter = false,
        DifferentFirstPageHeaderFooter = true,
        MirrorMargins = false,
        HorizontalPageBreak = false,
        StartingNumber = 1
    };
    section.PageSetup = pageSetup;

    var style = document.Styles[StyleNames.Normal]!;
    style.Font.Name = "Times New Roman";
    style.Font.Size = 10;

    style = document.Styles.AddStyle(MyCellStyle, StyleNames.Normal);
    style.Font.Name = "Times New Roman";
    style.Font.Size = 12;
    style.ParagraphFormat.Alignment = ParagraphAlignment.Center;
}
