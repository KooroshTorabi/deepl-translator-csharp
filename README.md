# DeepL Translator Web Application

A simple and elegant web application built with ASP.NET Core Razor Pages that provides real-time text translation using the DeepL API.

## 🌟 Features

- **Real-time Translation**: Instant text translation with Ajax requests
- **Clean UI**: Simple, user-friendly interface with Persian/Farsi labels
- **Responsive Design**: Works seamlessly on desktop and mobile devices
- **CSRF Protection**: Secure Ajax calls with anti-forgery token validation
- **Error Handling**: Comprehensive error handling for better user experience

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 9.0
- **Language**: C# 
- **Frontend**: Razor Pages with vanilla JavaScript
- **API**: DeepL Translation API
- **Architecture**: Razor Pages with Service layer pattern

## 📋 Prerequisites

Before running this project, make sure you have:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- A valid [DeepL API Key](https://www.deepl.com/pro-api)
- A text editor or IDE (Visual Studio, VS Code, or Rider)

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd TranslateWebPage
```

### 2. Configure DeepL API Key

Update the `appsettings.json` file with your DeepL API key:

```json
{
  "DeepL": {
    "ApiKey": "your-deepl-api-key-here"
  }
}
```

For development, you can also use `appsettings.Development.json`:

```json
{
  "DeepL": {
    "ApiKey": "your-development-api-key-here"
  }
}
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Run the Application

```bash
dotnet run
```

The application will start on `https://localhost:5001` (or the port specified in `Properties/launchSettings.json`).

## 📁 Project Structure

```
TranslateWebPage/
├── Pages/
│   ├── Index.cshtml           # Main translation page
│   ├── Index.cshtml.cs        # Page model with Ajax handler
│   ├── Error.cshtml           # Error page
│   ├── Privacy.cshtml         # Privacy page
│   └── Shared/
│       └── _Layout.cshtml     # Layout template
├── Services/
│   └── TranslateService.cs    # DeepL API integration service
├── wwwroot/
│   ├── css/                   # Stylesheets
│   ├── js/                    # JavaScript files
│   └── lib/                   # Client libraries
├── appsettings.json           # Application configuration
└── Program.cs                 # Application entry point
```

## 💡 How It Works

1. **User Input**: User enters English text in the input field
2. **Ajax Request**: JavaScript sends an asynchronous POST request to the server
3. **Translation Service**: Backend calls DeepL API to translate the text
4. **Response**: Translated text is returned and displayed without page reload

### Key Components

- **IndexModel**: Handles the Ajax POST request with `OnPostTranslateAjaxAsync` method
- **TranslateService**: Encapsulates DeepL API calls and error handling
- **Anti-Forgery Token**: Ensures secure Ajax requests with CSRF protection

## 🔒 Security

- Anti-forgery tokens are used to prevent CSRF attacks
- API keys are stored in configuration files (not in source code)
- Input validation on both client and server side

## 🎨 Customization

### Change Target Language

Edit the target language in `Pages/Index.cshtml.cs`:

```csharp
var result = await _translateService.TranslateAsync(inputText, "DE"); // Change "DE" to your desired language code
```

Supported language codes: `DE` (German), `FR` (French), `ES` (Spanish), `IT` (Italian), etc.

### Modify UI

The inline styles in `Pages/Index.cshtml` can be moved to `wwwroot/css/site.css` for better maintainability.

## 📝 API Usage

The application uses the DeepL API Free or Pro tier. Make sure to:

- Monitor your API usage
- Handle rate limiting appropriately
- Review DeepL's terms of service

## 🐛 Troubleshooting

### Ajax Not Working
- Ensure anti-forgery token is properly included
- Check browser console for JavaScript errors
- Verify the handler name matches: `?handler=TranslateAjax`

### API Errors
- Verify your DeepL API key is valid
- Check if you have remaining API quota
- Ensure network connectivity to DeepL servers

### Build Errors
- Make sure .NET 9.0 SDK is installed: `dotnet --version`
- Clean and rebuild: `dotnet clean && dotnet build`

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

## 📧 Contact

For questions or support, please open an issue on the repository.

---

**Built with ❤️ using ASP.NET Core and DeepL API**
