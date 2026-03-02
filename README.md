# WhatsApp-Sender
This project provides a robust solution for automating WhatsApp Web messages using Selenium WebDriver and C#. It uses a Singleton pattern to manage the browser session efficiently.

## Prerequisites

1.  **Google Chrome:** Ensure you have the latest version of Chrome installed.
2.  **ChromeDriver:** The project uses Selenium; make sure the ChromeDriver matches your browser version.

## Configuration

### 1. User Profile Setup
To avoid scanning the QR code every time you run the application, this project uses a local Chrome profile.
* Create an empty folder on your computer (e.g., `C:\WhatsApp_Profile`).
* In the `WhatsAppSender.cs` file, update the `CHROME_PROFILE_PATH` constant with your folder's path:
    ```csharp
    private const string CHROME_PROFILE_PATH = @"C:\Your\Custom\Path";
    ```

### 2. Headless Mode vs GUI
By default, the application runs in Headless Mode.
* **To see the browser:** Go to the `OpenDriver()` method and comment out the following line:
    ```csharp
    // options.AddArgument("--headless");
    ```

*Developed for educational purposes as part of an Informatics Engineering project (UCR).*
