using System.ComponentModel.DataAnnotations;

namespace Sandbox_.Abstraction;

public class Video
{
    private string _title;
    private string _author;
    private int _length;

    private List<Comment> _comments = new List<Comment>();


    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }

    public Video() {
    
    _title = "";
    _author = "";
    _length = 0;

    }

   
    public void Display()
    {
        Console.WriteLine($"Title: {_title} ");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length: {_length}");
        //display all the comments here do after you ahev writte the comments methdo in comments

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
        return _comments.Count; //built in method for lists
    }    


}



//track title author length (in seconds)

//list of comments return # of comments

