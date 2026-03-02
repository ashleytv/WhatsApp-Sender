using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace WhatsAppAutomation.Services
{
    /// <summary>
    /// Singleton class to manage WhatsApp Web automation using Selenium and Chrome Driver.
    /// </summary>
    internal class WhatsAppSender
    {
        private static readonly WhatsAppSender _instance = new WhatsAppSender();

        private const string WHATSAPP_URL = "https://web.whatsapp.com";
        
        // IMPORTANT: Ensure this path exists and is empty before the first run.
        private const string CHROME_PROFILE_PATH = @"C:\WhatsApp_Profile"; 
        
        private ChromeDriver _driver;
        private WebDriverWait _wait;

        private WhatsAppSender()
        {
            EnsureDriverIsReady();
        }

        /// <summary>
        /// Gets the singleton instance of the WhatsAppSender.
        /// </summary>
        public static WhatsAppSender Instance => _instance;

        /// <summary>
        /// Verifies if the driver is active; if not, it reinitializes the session.
        /// </summary>
        private void EnsureDriverIsReady()
        {
            if (!IsDriverReady())
                OpenDriver();
        }

        /// <summary>
        /// Checks the health of the current WebDriver session.
        /// </summary>
        /// <returns>True if the session is active, false otherwise.</returns>
        private bool IsDriverReady()
        {
            if (_driver == null) return false;

            try
            {
                _ = _driver.Url; 
                return true;
            }
            catch (WebDriverException)
            {
                return false;
            }
        }

        /// <summary>
        /// Configures and starts the ChromeDriver with specific arguments.
        /// </summary>
        private void OpenDriver()
        {
            var options = new ChromeOptions();

            // Comment the following line to run with a GUI
            options.AddArgument("--headless");

            options.AddArgument($"--user-data-dir={CHROME_PROFILE_PATH}");
            options.AddArgument("--profile-directory=Default");
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(60));

            OpenWhatsAppWeb();
        }

        /// <summary>
        /// Navigates to WhatsApp Web and waits for the main interface to load.
        /// </summary>
        public void OpenWhatsAppWeb()
        {
            if (!_driver.Url.Contains("web.whatsapp.com"))
            {
                _driver.Navigate().GoToUrl(WHATSAPP_URL);
                
                // Wait until the main chat search box is visible
                _wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//div[@contenteditable='true']")));
            }
        }

        /// <summary>
        /// Sends a text message to a specific phone number.
        /// </summary>
        /// <param name="phoneNumber">The recipient's phone number including country code.</param>
        /// <param name="message">The text message to send.</param>
        /// <returns>A string representing the final status: SUCCESS, ERROR, or PENDING.</returns>
        public string SendMessage(string phoneNumber, string message)
        {
            EnsureDriverIsReady();

            string status = "PENDING";
            string encodedMessage = Uri.EscapeDataString(message);

            try
            {
                // Direct URL for sending messages
                _driver.Navigate().GoToUrl($"{WHATSAPP_URL}/send?phone={phoneNumber}&text={encodedMessage}");

                // Wait for the "send" button area to be interactable
                IWebElement inputBox = _wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//div[@contenteditable='true'][@data-tab='10']")));

                // Delay to ensure scripts are loaded
                Thread.Sleep(1500); 
                inputBox.SendKeys(Keys.Enter);

                status = "SUCCESS";
            }
            catch (Exception ex)
            {
                status = "ERROR";
            }

            return status;
        }

        /// <summary>
        /// Properly closes the WebDriver session and releases resources.
        /// </summary>
        public void CloseDriver()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
    }
}