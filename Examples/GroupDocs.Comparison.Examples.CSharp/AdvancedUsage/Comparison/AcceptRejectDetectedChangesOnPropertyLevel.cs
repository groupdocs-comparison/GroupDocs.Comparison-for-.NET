using System;
using System.IO;

namespace GroupDocs.Comparison.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Comparison;
    using GroupDocs.Comparison.Result;
    using GroupDocs.Comparison.Options;
    
    /// <summary>
    /// This example demonstrates how to update changes from stream
    /// </summary>
    class AcceptRejectDetectedChangesOnPropertyLevel
    {
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # AcceptRejectDetectedChangesOnPropertyLevel : How to update changes for specific property\n");

            string outputDirectory = Constants.GetOutputDirectoryPath();
            string outputFileNameWithAcceptedChange = Path.Combine(outputDirectory, "ResultWithAcceptedChange.pptx");

            using (Comparer comparer = new Comparer(Constants.GetSampleFilePath(@"PropertyLevel\source.pptx")))
            {
                comparer.Add(Constants.GetSampleFilePath(@"PropertyLevel\target.pptx"));
                CompareOptions settings = new CompareOptions
                {
                    GenerateSummaryPage = false,
                    ShowDeletedContent = true,
                    DetectStyleChanges = true,
                    MarkChangedContent = true,
                    ShowInsertedContent = true
                };

                comparer.Compare(settings);
                var changes = comparer.GetChanges();
                foreach (ChangeInfo change in changes)
                {
                    foreach (StyleChangeInfo styleChange in change.StyleChanges)
                    {
                        if (styleChange.PropertyName == "Height" && DifferencePercent(styleChange) < 5)
                            styleChange.ComparisonAction = ComparisonAction.Reject;
                        else
                            styleChange.ComparisonAction = ComparisonAction.Accept;
                    }
                }

                comparer.ApplyChanges(outputFileNameWithAcceptedChange, new ApplyChangeOptions { Changes = changes });
            }
            Console.WriteLine($"\nChanges updated successfully.\nCheck output in {outputDirectory}.");
        }

        private static double DifferencePercent(StyleChangeInfo styleChange)
        {
            double oldValue = Convert.ToDouble(styleChange.OldValue);
            double newValue = Convert.ToDouble(styleChange.NewValue);
            double max = Math.Max(Math.Abs(oldValue), Math.Abs(newValue));
            return max == 0 ? 0 : Math.Abs(oldValue - newValue) / max * 100;
        }
    }
}
