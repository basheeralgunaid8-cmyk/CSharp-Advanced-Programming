using System;


public class NewsArticle
{
    public string Title { get; }
    public string Content { get; }

    public NewsArticle(string Title, string Content)
    {
        this.Title = Title;
        this.Content = Content;
    }
}

//You can keep NewsArticle as a normal application object
// and use the conventional event pattern by putting the article inside an EventArgs class:
public class ArticlePublishedEventArgs : EventArgs
{
    public NewsArticle Article { get; }

    public ArticlePublishedEventArgs(NewsArticle article)
    {
        Article = article;
    }
}
public class NewsPublisher
{
    public event EventHandler<ArticlePublishedEventArgs> ArticlePublished;

    public void PublishNews(string Title, string Content)
    {
        var Article = new NewsArticle(Title, Content);
        OnNewNewsPublish(Article);

    }

    private void OnNewNewsPublish(NewsArticle newsArticle)
    {
        ArticlePublished?.Invoke(this, new ArticlePublishedEventArgs(newsArticle));
    }


}

public class Subscriber
{
    public string Name { get; }

    public Subscriber(string Name)
    {
        this.Name = Name;
    }

    public void Subscribe(NewsPublisher publisher)
    {
        publisher.ArticlePublished += HandleNewNews;
    }

    public void UnSubscribe(NewsPublisher publisher)
    {
        publisher.ArticlePublished -= HandleNewNews;
    }
    private void HandleNewNews(
      object sender,
      ArticlePublishedEventArgs e)
    {
        NewsArticle article = e.Article;

        Console.WriteLine($"{Name} received an article:");
        Console.WriteLine($"Title: {article.Title}");
        Console.WriteLine($"Content: {article.Content}");
        Console.WriteLine();
    }
}

public class Program
{
    static void Main(string[] args)
    {
        var publisher = new NewsPublisher();

        var sara = new Subscriber("Sara");
        var ali = new Subscriber("Ali");

        // Both subscribers start listening.
        sara.Subscribe(publisher);
        ali.Subscribe(publisher);

        publisher.PublishNews("New driving test rules", "The driving test schedule has been updated.");

        // Ali stops listening.
        ali.UnSubscribe(publisher);

        publisher.PublishNews("Office hours", "The licensing office opens at 8:00 AM.");

        sara.UnSubscribe(publisher);


        publisher.PublishNews("Edition Update", "The final Editin will be  at 8:00 AM.");

        Console.ReadLine();
    }
}

