using dotenv.net;

namespace AISpeechVoiceToTextConsole.Configuration
{
    public static class AppConfiguration
    {
        internal static Func<DotEnvOptions, IDictionary<string, string>> ReadEnv = DotEnv.Read;
        internal static Action<DotEnvOptions> LoadEnv = DotEnv.Load;

        private static IDictionary<string, string>? envVars;

        private static IDictionary<string, string> EnvVars => envVars ??= Initialize();

        private static IDictionary<string, string> Initialize()
        {
            var environment = Environment.GetEnvironmentVariable("ENVIRONMENT");
            var envFileName = ".env";
            if (environment == "test")
                envFileName = ".env.test";
            else if (environment == "local") {
                envFileName = ".env.local";
            }
            var envFile = ResolveEnvFilePath(envFileName);
            Console.WriteLine($"Loading environment file: {envFile}");
            var options = new DotEnvOptions(envFilePaths: new[] { envFile });
            LoadEnv(options);
            return ReadEnv(options);
        }

        private static string ResolveEnvFilePath(string fileName)
        {
            foreach (var startDir in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                var dir = new DirectoryInfo(startDir);
                for (var i = 0; dir is not null && i < 6; i++, dir = dir.Parent)
                {
                    var candidate = Path.Combine(dir.FullName, fileName);
                    if (File.Exists(candidate))
                        return candidate;
                }
            }
            return fileName;
        }
        internal static void ResetForTests() => envVars = null;

        public static string environment => 
            EnvVars["ENVIRONMENT"] 
            ?? throw new InvalidOperationException("ENVIRONMENT environment variable is not set");

        public static string azureSubscriptionKey => 
            EnvVars["AZURE_SUBSCRIPTION_KEY"] 
            ?? throw new InvalidOperationException("AZURE_SUBSCRIPTION_KEY environment variable is not set");

        public static string azureServiceRegion =>
            EnvVars["AZURE_SERVICE_REGION"] 
            ?? throw new InvalidOperationException("AZURE_SERVICE_REGION environment variable is not set");

        public static string soundFilePath =>
            EnvVars["SOUND_FILE_PATH"] 
            ?? throw new InvalidOperationException("SOUND_FILE_PATH environment variable is not set");
        

        public static void ValidateConfiguration()
        {
            try
            {
                _ = environment;
                _ = azureSubscriptionKey;
                _ = azureServiceRegion; 
                _ = soundFilePath; 
                Console.WriteLine("✓ Configuration validation passed");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"✗ Configuration validation failed: {ex.Message}");
                throw;
            }
        }
    }
    
}