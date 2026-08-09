namespace XClone.Domain.Entities;

public class Post
{
    
    private Guid _id;
    private Guid _authorId;
    private string _content;

    public Post()
    {
        _id = Guid.NewGuid();
        _authorId = Guid.Empty;
        _content = string.Empty;
    }

    public Guid Id
    {
        get { return _id; }
    }

    public Guid AuthorId
    {
        get { return _authorId; }
    }

    public string Content
    {
        get { return _content; }
        set { _content = value; }
    }
}