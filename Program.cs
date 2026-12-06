using System;
using System.Threading.Tasks;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using AISpeechVoiceToTextConsole.Configuration;

class Program
{
    private static readonly string subscriptionKey = AppConfiguration.azureSubscriptionKey;
    private static readonly string serviceRegion = AppConfiguration.azureServiceRegion;
    private static readonly string audioFilePath = AppConfiguration.soundFilePath;

    static async Task Main(string[] args)
    {
        var speechConfig = SpeechConfig.FromSubscription(subscriptionKey, serviceRegion);
        
        using var audioConfig = AudioConfig.FromWavFileInput(audioFilePath);
        using var recognizer = new SpeechRecognizer(speechConfig, audioConfig);

        recognizer.Recognizing += (s, e) => {
            Console.WriteLine($"Text recognizing: {e.Result.Text}");
        };

        recognizer.Recognized += (s, e) => {
            if (e.Result.Reason == ResultReason.RecognizedSpeech)
            {
                Console.WriteLine($"Text recognized: {e.Result.Text}");
            }
            else if (e.Result.Reason == ResultReason.NoMatch)
            {
                Console.WriteLine("The sound could not be recognized.");
            }
        };

        recognizer.Canceled += (s, e) => {
            Console.WriteLine($"CANCELED: Reason={e.Reason}");

            if (e.Reason == CancellationReason.Error)
            {
                Console.WriteLine($"CANCELED: ErrorCode={e.ErrorCode}");
                Console.WriteLine($"CANCELED: ErrorDetails={e.ErrorDetails}");
                Console.WriteLine("CANCELED: Did you update the subscription info?");
            }
        };

        recognizer.SessionStarted += (s, e) => {
            Console.WriteLine("\nSession started.");
        };

        recognizer.SessionStopped += (s, e) => {
            Console.WriteLine("\nSession stopped.");
            Console.WriteLine("\nRecognition finished.");
        };

        await recognizer.StartContinuousRecognitionAsync().ConfigureAwait(false);

        Console.WriteLine("Press any key to stop...");
        Console.ReadKey();

        await recognizer.StopContinuousRecognitionAsync().ConfigureAwait(false);
    }
}
