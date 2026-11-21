class Program
{
    static void Main(string[] args)
    {
        List<Scripture> library = new List<Scripture>();

        foreach (string line in File.ReadAllLines("scriptures.txt"))
        {
            string[] parts = line.Split('|');
            string book = parts[0];
            int chapter = int.Parse(parts[1]);
            int startVerse = int.Parse(parts[2]);
            int endVerse = int.Parse(parts[3]);
            string text = parts[4];

            if (endVerse == 0)
            {
                library.Add(new Scripture(book, chapter, startVerse, text));
            }
            else
            {
                library.Add(new Scripture(book, chapter, startVerse, endVerse, text));
            }
        }

        Random random = new Random();
        Scripture myScripture = library[random.Next(library.Count)];

        while (true)
        {
            Console.Clear();
            myScripture.ShowScripture();

            if (myScripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine("Press Enter to hide words or type quit:");
            string input = Console.ReadLine();

            if (input.Trim().ToLower() == "quit")
            {
                break;
            }

            myScripture.HideRandomWords();
        }
    }
}