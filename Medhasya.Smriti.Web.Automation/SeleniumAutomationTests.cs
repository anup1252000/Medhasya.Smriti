using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Xunit;
using System.Diagnostics;

namespace Medhasya.Smriti.Web.Automation
{
    /// <summary>
    /// Base class for automation tests with common setup
    /// </summary>
    public abstract class AutomationTestBase : IDisposable
    {
        protected IWebDriver _driver;
  protected WebDriverWait _wait;
    protected readonly string _baseUrl = "https://localhost:5004";
        protected const int DefaultWaitSeconds = 15;

 protected AutomationTestBase()
        {
            InitializeDriver();
     }

        protected virtual void InitializeDriver()
   {
     var options = new ChromeOptions();
       options.AddArgument("--no-sandbox");
         options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--disable-gpu");
     options.AddArgument("--disable-extensions");
            options.AddArgument("--disable-plugins");
          // options.AddArgument("--headless=new");
         options.AddArgument("--no-first-run");
options.AddArgument("--no-default-browser-check");

     try
   {
_driver = new ChromeDriver(options);
 _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(DefaultWaitSeconds);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(DefaultWaitSeconds));
    }
            catch (Exception ex)
      {
        throw new Exception("Failed to initialize ChromeDriver. Ensure Chrome browser is installed and ChromeDriver is in PATH.", ex);
        }
        }

        protected virtual void NavigateTo(string path)
        {
            try
            {
                var url = $"{_baseUrl}{path}";
           _driver.Navigate().GoToUrl(url);
       System.Threading.Thread.Sleep(1500);
            }
  catch (WebDriverException ex) when (ex.Message.Contains("ERR_CONNECTION_REFUSED"))
            {
        throw new Exception($"Connection refused: Make sure the web application is running on {_baseUrl}", ex);
      }
        }

        public virtual void Dispose()
        {
    try
     {
         _driver?.Quit();
     }
   catch { }
      }
    }

  /// <summary>
    /// Tests for Search Page functionality
    /// </summary>
    public class SearchPageAutomationTests : AutomationTestBase
    {
        [Fact(DisplayName = "Search Page - Loads Successfully")]
  public void SearchPage_LoadsSuccessfully()
        {
       NavigateTo("/Search");
    Assert.NotNull(_driver.FindElement(By.ClassName("col-lg-3")));
Assert.NotNull(_driver.FindElement(By.ClassName("col-lg-9")));
       Assert.False(string.IsNullOrEmpty(_driver.Title));
        }

        [Fact(DisplayName = "Search Page - Filters Display Correctly")]
        public void SearchFilters_DisplayedCorrectly()
        {
       NavigateTo("/Search");
    var filterCards = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("card")));
Assert.NotEmpty(filterCards);

      var searchInput = _driver.FindElements(By.Name("query"));
  Assert.NotEmpty(searchInput);

     var input = searchInput.First();
     Assert.True(input.Displayed);
         Assert.True(input.Enabled);
        }

 [Fact(DisplayName = "Search Page - Search With Valid Query")]
        public void Search_WithValidQuery_ReturnsResults()
        {
     NavigateTo("/Search");
   var searchInput = _wait.Until(ExpectedConditions.ElementToBeClickable(By.Name("query")));

          searchInput.Clear();
            searchInput.SendKeys("test");

            var searchButton = _driver.FindElements(By.XPath("//button[contains(text(), 'Search')]")).FirstOrDefault();
         if (searchButton != null)
    {
        searchButton.Click();
     System.Threading.Thread.Sleep(2000);

   var resultCards = _driver.FindElements(By.ClassName("card"));
      Assert.True(resultCards.Count > 0);
      }
        }

        [Fact(DisplayName = "Search Page - Responsive Mobile Layout")]
        public void SearchResponsiveness_MobileView_Works()
        {
    _driver.Manage().Window.Size = new System.Drawing.Size(375, 812);
            NavigateTo("/Search");

       var filterSection = _driver.FindElements(By.ClassName("col-lg-3"));
 Assert.NotEmpty(filterSection);

   var searchInput = _driver.FindElement(By.Name("query"));
          Assert.True(searchInput.Enabled);
    }

        [Fact(DisplayName = "Search Page - Page Title Verification")]
 public void SearchPage_VerifyPageTitle()
        {
  NavigateTo("/Search");
     Assert.False(string.IsNullOrEmpty(_driver.Title));
        }
  }

    /// <summary>
    /// Tests for Profile Page functionality
    /// </summary>
    public class ProfilePageAutomationTests : AutomationTestBase
    {
        [Fact(DisplayName = "Profile Page - Loads Successfully")]
   public void ProfilePage_LoadsSuccessfully()
 {
      NavigateTo("/Profile");
            var profileHeaders = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("profile-header")));
   Assert.NotEmpty(profileHeaders);
        }

        [Fact(DisplayName = "Profile Page - User Info Displayed")]
        public void ProfileHeader_DisplaysUserInfo()
        {
     NavigateTo("/Profile");
    var avatars = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("profile-avatar")));
  Assert.NotEmpty(avatars);

            var avatar = avatars.First();
    Assert.True(avatar.Displayed);
        }

        [Fact(DisplayName = "Profile Page - Statistics Section")]
        public void ProfileStatistics_Displayed()
   {
            NavigateTo("/Profile");
 var statItems = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("stat-item")));

      Assert.NotEmpty(statItems);
         Assert.True(statItems.Count >= 3);
        }

        [Fact(DisplayName = "Profile Page - Mobile Responsive")]
        public void ProfilePage_MobileResponsive()
 {
  _driver.Manage().Window.Size = new System.Drawing.Size(375, 812);
          NavigateTo("/Profile");

     var profileInfo = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("profile-info")));
         Assert.NotEmpty(profileInfo);
        }
    }

    /// <summary>
    /// Tests for Feed Page functionality
    /// </summary>
    public class FeedPageAutomationTests : AutomationTestBase
    {
        [Fact(DisplayName = "Feed Page - Loads Successfully")]
        public void FeedPage_LoadsSuccessfully()
 {
   NavigateTo("/Feed");
            var feedCards = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("post-card")));
      Assert.NotEmpty(feedCards);
  }

 [Fact(DisplayName = "Feed Page - Compose Box Displayed")]
        public void ComposeBox_IsDisplayed()
        {
       NavigateTo("/Feed");
         var composeBoxes = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("compose-box")));
     Assert.NotEmpty(composeBoxes);

            var composeBox = composeBoxes.First();
    Assert.True(composeBox.Displayed);
        }

        [Fact(DisplayName = "Feed Page - Post Action Buttons")]
        public void PostAction_ButtonsAreClickable()
        {
      NavigateTo("/Feed");
    var actionButtons = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("post-action-btn")));

            Assert.NotEmpty(actionButtons);

   foreach (var button in actionButtons.Take(3))
     {
         Assert.True(button.Enabled);
   Assert.True(button.Displayed);
         }
        }

        [Fact(DisplayName = "Feed Page - Load Time Performance")]
        public void FeedPageLoadTime_WithinAcceptableLimit()
        {
            var stopwatch = Stopwatch.StartNew();
            NavigateTo("/Feed");

  var postCards = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("post-card")));
     stopwatch.Stop();

 Assert.NotEmpty(postCards);
    Assert.True(stopwatch.ElapsedMilliseconds < 8000,
      $"Page load time ({stopwatch.ElapsedMilliseconds}ms) exceeded acceptable limit (8000ms)");
        }

        [Fact(DisplayName = "Feed Page - Post Cards Have Content")]
        public void PostCards_HaveContent()
 {
 NavigateTo("/Feed");
    var postCards = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("post-card")));
   var firstCard = postCards.First();

            Assert.NotEmpty(firstCard.Text);
    Assert.True(firstCard.Displayed);
      }

     [Fact(DisplayName = "Feed Page - Mobile Responsive")]
     public void FeedPage_MobileResponsive()
        {
 _driver.Manage().Window.Size = new System.Drawing.Size(375, 812);
    NavigateTo("/Feed");

          var postCards = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("post-card")));
   Assert.NotEmpty(postCards);
        }
    }

    /// <summary>
    /// Tests for Connections Page functionality
    /// </summary>
    public class ConnectionsPageAutomationTests : AutomationTestBase
    {
        [Fact(DisplayName = "Connections Page - Loads Successfully")]
        public void ConnectionsPage_LoadsSuccessfully()
 {
        NavigateTo("/Connections");
            Assert.False(string.IsNullOrEmpty(_driver.Title));
        }

        [Fact(DisplayName = "Connections Page - Main Content Visible")]
        public void ConnectionsPage_MainContentVisible()
    {
       NavigateTo("/Connections");
     var pageElements = _driver.FindElements(By.TagName("main"));
            Assert.NotEmpty(pageElements);
 if (pageElements.Count > 0)
   {
           Assert.True(pageElements.First().Displayed);
            }
        }
}

    /// <summary>
    /// Tests for Notifications Page functionality
    /// </summary>
    public class NotificationsPageAutomationTests : AutomationTestBase
    {
        [Fact(DisplayName = "Notifications Page - Loads Successfully")]
     public void NotificationsPage_LoadsSuccessfully()
{
            NavigateTo("/Notifications");
         Assert.False(string.IsNullOrEmpty(_driver.Title));
        }

        [Fact(DisplayName = "Notifications Page - Page Content Present")]
        public void NotificationsPage_ContentPresent()
 {
      NavigateTo("/Notifications");
    var pageElements = _driver.FindElements(By.TagName("main"));
         Assert.NotEmpty(pageElements);
        }
    }

    /// <summary>
    /// Tests for Navigation
  /// </summary>
    public class NavigationTests : AutomationTestBase
    {
     [Fact(DisplayName = "Navigation - All Main Links Present")]
        public void Navigation_AllLinksPresent()
      {
 NavigateTo("/Feed");
     var navLinks = _wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName("nav-link")));
            Assert.NotEmpty(navLinks);

         var linkTexts = navLinks.Select(x => x.Text).ToList();
        Assert.True(linkTexts.Count >= 3);
        }

      [Fact(DisplayName = "Navigation - Feed Link Works")]
 public void Navigation_FeedLinkWorks()
        {
       NavigateTo("/Search");
        var feedLink = _driver.FindElements(By.XPath("//a[contains(., 'Feed')]")).FirstOrDefault();

  if (feedLink != null)
   {
     feedLink.Click();
            System.Threading.Thread.Sleep(1000);
                Assert.Contains("/Feed", _driver.Url);
   }
        }

    [Fact(DisplayName = "Navigation - Search Link Works")]
      public void Navigation_SearchLinkWorks()
        {
            NavigateTo("/Feed");
     var searchLink = _driver.FindElements(By.XPath("//a[contains(., 'Search')]")).FirstOrDefault();

   if (searchLink != null)
        {
     searchLink.Click();
     System.Threading.Thread.Sleep(1000);
                Assert.Contains("/Search", _driver.Url);
 }
        }
    }

  /// <summary>
    /// Tests for responsive design
    /// </summary>
    public class ResponsiveDesignTests : AutomationTestBase
    {
        [Theory(DisplayName = "Responsive Design - Works on Different Screen Sizes")]
        [InlineData(1920, 1080, "Desktop")]
     [InlineData(768, 1024, "Tablet")]
    [InlineData(375, 812, "Mobile")]
      public void ResponsiveDesign_WorksOnDifferentScreenSizes(int width, int height, string device)
        {
  _driver.Manage().Window.Size = new System.Drawing.Size(width, height);
          NavigateTo("/Feed");

  var pageElements = _driver.FindElements(By.TagName("main"));
        Assert.NotEmpty(pageElements);
            if (pageElements.Count > 0)
{
          Assert.True(pageElements.First().Displayed);
            }
      }
    }
}
