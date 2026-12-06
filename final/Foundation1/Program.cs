namespace Sandbox_.Abstraction;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        
        Video video1 = new Video();
        video1._title = "Learning C# Classes";
        video1._author = "CodeWithSam";
        video1._length = 600;

        Comment comment = new Comment();
        comment._name = "Alex";
        comment._text = "Great explanation of classes!";
        video1.AddComment(comment);

        comment = new Comment();
        comment._name = "Jordan";
        comment._text = "This helped me finish my assignment.";
        video1.AddComment(comment);

        comment = new Comment();
        comment._name = "Taylor";
        comment._text = "Could you do one on inheritance next?";
        video1.AddComment(comment);

        videos.Add(video1);

        
        Video video2 = new Video();
        video2._title = "Understanding Abstraction";
        video2._author = "DevDaily";
        video2._length = 480;

        comment = new Comment();
        comment._name = "Morgan";
        comment._text = "Finally makes sense!";
        video2.AddComment(comment);

        comment = new Comment();
        comment._name = "Riley";
        comment._text = "The examples were really clear.";
        video2.AddComment(comment);

        comment = new Comment();
        comment._name = "Casey";
        comment._text = "Subscribed!";
        video2.AddComment(comment);

        videos.Add(video2);

        
        Video video3 = new Video();
        video3._title = "Lists and Loops in C#";
        video3._author = "CodeWithSam";
        video3._length = 720;

        comment = new Comment();
        comment._name = "Jamie";
        comment._text = "The foreach part was my favorite.";
        video3.AddComment(comment);

        comment = new Comment();
        comment._name = "Drew";
        comment._text = "Please slow down a little.";
        video3.AddComment(comment);

        comment = new Comment();
        comment._name = "Quinn";
        comment._text = "Thanks for the tips!";
        video3.AddComment(comment);

        videos.Add(video3);

        
        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();
        }
    }
}