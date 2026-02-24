using System;

namespace day_3;

class User
{
    public string UserName {get; set;}
    public int FollowerCount;

    public User(string username, int followercount)
    {
        UserName=username;
        FollowerCount=followercount;
    }
    public virtual void ViewActivity()
    {
 System.Console.WriteLine($"{UserName} watch your acitivity.");       
    }
    
}
class RegularUser: User
{
 public RegularUser(string username, int followercount): base(username, followercount)
    {
        
    }  
    public override void ViewActivity()
    {
        System.Console.WriteLine($"You're the real bloger.{UserName} {FollowerCount} ");
    } 
}
class Influencer: User
{
    public Influencer(string username, int folowercout): base(username, folowercout)
    {
        
    }
    public override void ViewActivity()
    {
        System.Console.WriteLine("Blogeri tozzza");
    }
  }
