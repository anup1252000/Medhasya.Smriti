using Xunit;

namespace Medhasya.Smriti.Web.UnitTest.UI
{
    public class UIPerformanceTests
    {
    /// <summary>
        /// Test CSS file size performance
      /// </summary>
        [Fact]
        public void CSSFileSize_ShouldNotExceedReasonableLimit()
        {
   // Arrange
       const int maxSizeKB = 100; // CSS file should not exceed 100KB
     var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
        @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

     // Act
            var fileInfo = new FileInfo(cssFilePath);
      var fileSizeKB = fileInfo.Length / 1024;

    // Assert
            Assert.True(fileSizeKB <= maxSizeKB, $"CSS file size ({fileSizeKB}KB) exceeds limit ({maxSizeKB}KB)");
      }

        /// <summary>
        /// Test that critical CSS selectors are optimized
    /// </summary>
        [Fact]
        public void CSSSelectors_ShouldBeOptimized()
        {
   // Arrange
            var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
 @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

         // Act
          var cssContent = File.ReadAllText(cssFilePath);

// Assert - Check for non-optimized selectors
    Assert.DoesNotContain("* {", cssContent);
            Assert.DoesNotContain("div > span > a", cssContent);
        }

        /// <summary>
        /// Test animation performance
 /// </summary>
        [Fact]
        public void Animations_ShouldUseGPUAcceleration()
        {
    // Arrange
var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
             @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

            // Act
  var cssContent = File.ReadAllText(cssFilePath);

    // Assert - Check for GPU-accelerated properties
            var hasWillChange = cssContent.Contains("will-change");
        var hasTransform = cssContent.Contains("transform");
         var hasOpacity = cssContent.Contains("opacity");

            Assert.True(hasTransform || hasOpacity || hasWillChange,
         "Animations should use GPU-accelerated properties like transform, opacity, or will-change");
        }

        /// <summary>
        /// Test layout reflow optimization
  /// </summary>
 [Fact]
        public void Layout_ShouldAvoidReflows()
      {
            // Arrange
var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
     @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

      // Act
    var cssContent = File.ReadAllText(cssFilePath);

   // Assert - Check for reflow-triggering properties in hover states
 var lines = cssContent.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
        var hasProblematicHovers = false;

      for (int i = 0; i < lines.Length - 1; i++)
      {
       if (lines[i].Contains(":hover"))
                {
    var nextLines = string.Join(" ", lines.Skip(i).Take(5));
    if (nextLines.Contains("width") || nextLines.Contains("height") || nextLines.Contains("padding"))
        {
     hasProblematicHovers = true;
     break;
        }
    }
      }

            Assert.False(hasProblematicHovers, "Hover states should not trigger layout reflows");
        }

        /// <summary>
        /// Test font loading optimization
        /// </summary>
      [Fact]
        public void FontLoading_ShouldBeOptimized()
        {
       // Arrange & Act
 var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
   @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");
            var cssContent = File.ReadAllText(cssFilePath);

 // Check if using system fonts as fallback
            Assert.True(cssContent.Contains("system-ui") || cssContent.Contains("Segoe UI"),
        "Should use system fonts for better performance");
        }

        /// <summary>
        /// Test for unused CSS rules
        /// </summary>
        [Fact]
  public void CSSRules_ShouldNotHaveExcessiveProperties()
        {
            // Arrange
            var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

 // Act
       var cssContent = File.ReadAllText(cssFilePath);
     var rules = cssContent.Split(new[] { "}" }, StringSplitOptions.None);

 // Assert
            var excessiveRuleCount = 0;
            foreach (var rule in rules)
    {
     if (string.IsNullOrWhiteSpace(rule)) continue;

     var properties = rule.Split(new[] { ";" }, StringSplitOptions.None).Length;

     // Each rule should not exceed 15 properties for maintainability
       if (properties > 15)
{
   excessiveRuleCount++;
        }
      }

            // Allow some rules to have more properties, but not too many
    Assert.True(excessiveRuleCount < 5,
 $"Too many CSS rules with excessive properties ({excessiveRuleCount}). Keep rules focused.");
        }

     /// <summary>
        /// Test that box-shadow is not overused
        /// </summary>
        [Fact]
   public void BoxShadows_ShouldBeMinimal()
        {
      // Arrange
            var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
       @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

            // Act
       var cssContent = File.ReadAllText(cssFilePath);
     var boxShadowCount = cssContent.Split(new[] { "box-shadow" }, StringSplitOptions.None).Length - 1;

// Assert - box-shadow should be used sparingly (not more than 30 times for performance)
            Assert.True(boxShadowCount <= 30,
      $"Box-shadow is used {boxShadowCount} times. Should be used sparingly for performance.");
  }

        /// <summary>
        /// Test CSS file exists
        /// </summary>
        [Fact]
        public void CSSFile_Exists()
     {
         // Arrange & Act
         var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
 @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

    // Assert
    Assert.True(File.Exists(cssFilePath), "CSS file should exist");
   }

        /// <summary>
   /// Test CSS file is not empty
  /// </summary>
        [Fact]
        public void CSSFile_ShouldNotBeEmpty()
      {
   // Arrange
            var cssFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
  @"..\..\..\..\Medhasya.Smriti.Web\wwwroot\css\site-modern.css");

     // Act
    var fileInfo = new FileInfo(cssFilePath);

            // Assert
      Assert.True(fileInfo.Length > 0, "CSS file should not be empty");
        }
    }
}
