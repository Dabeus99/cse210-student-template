using System.ComponentModel.DataAnnotations;

namespace Sandbox_.Abstraction;

public class Video
{
    public string _title;
    public string _author;
    public int _length;

    public List<Comment> _comments = new List<Comment>();


    


   
    public void Display()
    {
        Console.WriteLine($"Title: {_title} ");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length: {_length}");

        Console.WriteLine($"Number of comments: {GetNumOfComments()}");

        foreach (Comment comment in _comments)
        {
            comment.Display();
        }

    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

     public int GetNumOfComments()
    {
        return _comments.Count;
    }    


}




