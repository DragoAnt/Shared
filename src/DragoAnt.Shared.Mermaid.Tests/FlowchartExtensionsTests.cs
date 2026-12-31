using System.Globalization;

namespace DragoAnt.Shared.Mermaid.Tests;

public class FlowchartExtensionsTests
{
    [Fact]
    public void CreationTest()
    {
        var graph = new FlowchartGraph
        {
            Direction = FlowchartGraphDirection.TD
        };

        //--Counterparties
        var counterpartiesClass = graph.GetOrAddStyleClass("counterpartiesClass")
            .SetFill("#ccffcc")
            .SetStrokeWidth("2px")
            .SetStrokeDashArray("2 2");

        graph.GetOrAdd("Domain_Counterparties", "Counterparties", 2, styleClassId: counterpartiesClass);

        graph.GetOrAdd("Country", parentItemId: "Domain_Counterparties", direction: FlowchartGraphDirection.LR);
        graph.GetOrAdd("Country_States", "States#\"{}()[]<>%~='", parentItemId: "Country", shape: FlowchartShape.Hexagon);

        graph.GetOrAdd("CountryState", parentItemId: "Domain_Counterparties", direction: FlowchartGraphDirection.LR);
        graph.GetOrAdd("CountryState_Country", "Country", parentItemId: "CountryState", shape: FlowchartShape.BoxRoundEdges);

        //--Client
        var clientClass = graph.AddStyleClass(counterpartiesClass.Copy("clientClass")
            .SetFill("#bbf"));

        graph.GetOrAdd("Domain_Client", "Client", 1, styleClassId: clientClass);

        graph.GetOrAdd("Person", parentItemId: "Domain_Client", direction: FlowchartGraphDirection.LR);
        graph.GetOrAdd("Person_Country", "Country", parentItemId: "Person", shape: FlowchartShape.BoxRoundEdges);


        graph.GetOrAdd("Domain_Standalone", "Standalone", 1);
        graph.GetOrAdd("EntityStandalone", "EntityStandalone", parentItemId: "Domain_Standalone");

        graph.AddRelation("Country", "Person_Country", "fa:fa-1 CountryId fa:fa-N",
            FlowchartRelationLineEnding.None,
            FlowchartRelationLineStyle.BoldLine,
            0, FlowchartRelationLineEnding.None);
        graph.AddRelation("Country", "Person_Country", "fa:fa-1 CountryId fa:fa-N", FlowchartRelationLineEnding.None, FlowchartRelationLineStyle.BoldLine, 3);
        graph.AddRelation("Country_States", "CountryState_Country", "fa:fa-1 CountryId #\"{}()[]<>%~=' fa:fa-N", FlowchartRelationLineEnding.Arrow,
            FlowchartRelationLineStyle.Dots);

        graph.AddItemInteractionCallback("CountryState_Country", $"call exampleCallback(DragoAnt.Domain.CountryState.Country)",
            "Click for copy R# search string");

        graph.AddItemInteractionLink("Person_Country", "https://google.com", "Test link to https://google.com");

        graph.AddItemInteractionTooltip("Country_States", "Test tooltip #{}()[]%~='");

        //graph.CleanNodesWithoutRelations();

        var outputEditor = graph.ToString(MermaidPrintConfig.Normal);
        var outputHtml = graph.ToString(MermaidPrintConfig.ForHtml);
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("sv-SE")]
    [InlineData("tr-TR")]
    public void OrderDoesNotDependOnTheCurrentCulture(string culture)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            var expected = Print();

            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            Print().Should().Be(expected);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }

        static string? Print()
        {
            var graph = new FlowchartGraph();
            // sv-SE sorts Ä after Z, tr-TR sorts ı before i
            foreach (var id in new[] { "Zebra", "Ärger", "Bern", "ız", "ia" })
            {
                graph.GetOrAdd(id);
                graph.AddItemInteractionLink(id, "https://example.com");
            }

            return graph.ToString();
        }
    }

    [Theory]
    [InlineData("""Country#"{}()[]<>%~='""", "Country#_____________")]
    public void TestRestrictedSymbols(string value, string expected)
    {
        MermaidHelper.ReplaceRestrictedSymbols(value).Should().Be(expected);
    }
}