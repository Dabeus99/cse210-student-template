namespace Sandbox_.Abstraction;
using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        Comment comment = new Comment(
             "Dallin",
             "This is a helpful video."
             
        );

        comment.Display();

        Video video = new Video("Learning C#", "Dallin", 180);

        video.AddComment(new Comment("Sarah", "This was hepful."));
        video.AddComment(new Comment("Sarah", "This was hepful."));
        video.AddComment(new Comment("Sarah", "This was hepful."));
        video.AddComment(new Comment("Sarah", "This was hepful."));

        video.Display();

    }
}
