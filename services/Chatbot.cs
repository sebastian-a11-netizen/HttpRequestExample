namespace Services
{
    public class Chatbot
    {
        private readonly Response response;
        private readonly Voice voice;

        public Chatbot()
        {
            response = new Response();
            voice = new Voice();
        }

        public async Task StartChatAsync()
        {
            while (true)
            {
                Console.Write("User: ");
                var inputUser = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(inputUser))
                    break;

                var resText = await response.GetAsync(inputUser);

                Console.WriteLine("Bot: " + resText);
                await voice.ReadAsync(resText);
            }
        }
    }
}