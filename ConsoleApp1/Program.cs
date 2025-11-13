using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        TaoDanhSachThuNghiem.TaoDanhSachThu();
        List<User> users = BstUser.Instance.Duyet();
        string n = users[2].Username;
        Node temp = BstUser.Instance.Search(hash.inthash(n));
        if(temp == null )
        {
            Console.WriteLine("sdadad");
        }
        Console.ReadKey();
        
    }
}
public class Node
{
    public User user;

    public Node left, right;

    public Node(User user)
    {

        this.user = user;
        left = null;
        right = null;

    }

}

public class BstUser
{
    private static readonly Lazy<BstUser> _instance = new Lazy<BstUser>(() => new BstUser());

    public static BstUser Instance => _instance.Value;

    public Node root;

    public void Insert(User user)
    {
        if (root == null)
        {
            root = new Node(user);
        }
        else
        {
            InsertNode(root, user);
        }
    }

    private void InsertNode(Node node, User ID)
    {
        if (ID.Id > node.user.Id)
        {
            if (node.right == null)
            {
                node.right = new Node(ID);
            }
            else
                InsertNode(node.right, ID);
        }
        else
        {
            if (node.left == null)
            {
                node.left = new Node(ID);
            }
            else
                InsertNode(node.left, ID);
        }
    }
    public Node Search(int user)
    {
        Node temp = SearchNode(root, user);
        return temp != null ? temp : null;
    }
    private Node SearchNode(Node node, int user)
    {
        if (node != null && node.user.Id < user)
        {
            return SearchNode(node.right, user);
        }
        else if (node != null && node.user.Id > user)
        {
            return SearchNode(node.left, user);
        }
        return node;
    }

    public void Remove(int Id)
    {
        root = RemoveNode(root, Id);
    }
    public Node RemoveNode(Node root, int Id)
    {
        if (root == null)
            return root;
        if (Id > root.user.Id)
            root.right = RemoveNode(root.right, Id);
        else if (Id < root.user.Id)
            root.left = RemoveNode(root.left, Id);
        else
        {
            if (root.left == null)
                return root.right;
            else if (root.right == null)
                return root.left;

            Node temp = MinNode(root.right);

            root.right = RemoveNode(root.right, temp.user.Id);

            root.user = temp.user;

        }
        return root;
    }
    public Node MinNode(Node root)
    {
        if (root.left != null)
            return MinNode(root.left);
        return root;
    }

    public List<User> Duyet()
    {
        List<User> temp = new List<User>();
        DuyetCay(root, temp);
        return temp;
    }

    public void DuyetCay(Node root, List<User> users)
    {
        if (root == null)
            return;
        users.Add(root.user);
        DuyetCay(root.left, users);
        DuyetCay(root.right, users);
    }
}

public class TaoDanhSachThuNghiem
{
    public static void TaoDanhSachThu()
    {
        List<User> users = new List<User>
            {
                new User("player1", "pass123", "Nguyễn Văn A", "0912345678", new DateTime(2000, 1, 10), "Nam", Rank.Bronze, GameAchievement.FirstBlood, 5, 10.5f, 1200),
                new User("player2", "abc456", "Trần Thị B", "0923456789", new DateTime(1998, 5, 15), "Nữ", Rank.Silver, GameAchievement.SharpShooter, 10, 20.2f, 2500),
                new User("player3", "xyz789", "Lê Văn C", "0934567890", new DateTime(2002, 3, 20), "Nam", Rank.Gold, GameAchievement.Unstoppable, 15, 35.7f, 5000),
                new User("player4", "qwe123", "Phạm Thị D", "0945678901", new DateTime(1999, 7, 30), "Nữ", Rank.Platinum, GameAchievement.Survivor, 20, 50.1f, 7000),
                new User("player5", "zxc456", "Hoàng Văn E", "0956789012", new DateTime(2001, 12, 5), "Nam", Rank.Diamond, GameAchievement.Explorer, 25, 65.3f, 8500),
                new User("player6", "asd789", "Đỗ Thị F", "0967890123", new DateTime(1997, 4, 18), "Nữ", Rank.Master, GameAchievement.SpeedRunner, 30, 80.6f, 9500),
                new User("player7", "jkl123", "Lương Văn G", "0978901234", new DateTime(1996, 9, 22), "Nam", Rank.Master, GameAchievement.MasterCollector, 35, 95.8f, 11000),
                new User("player8", "ghj456", "Ngô Thị H", "0989012345", new DateTime(2003, 6, 8), "Nữ", Rank.Challenger, GameAchievement.LegendaryHero, 40, 110.4f, 13000),
                new User("player9", "bnm789", "Tạ Văn I", "0990123456", new DateTime(2004, 2, 28), "Nam", Rank.Bronze, GameAchievement.StealthMaster, 8, 15.2f, 1600),
                new User("player10", "vbn123", "Phạm Thị J", "0901234567", new DateTime(2005, 8, 14), "Nữ", Rank.Silver, GameAchievement.PuzzleSolver, 12, 25.4f, 3000)
            };

        foreach (User user in users)
        {
            BstUser.Instance.Insert(user);
        }

    }
}

public enum GameAchievement
{
    FirstBlood,
    SharpShooter,
    Unstoppable,
    Survivor,
    Explorer,
    SpeedRunner,
    MasterCollector,
    LegendaryHero,
    StealthMaster,
    PuzzleSolver
}
public enum Rank
{
    Bronze,
    Silver,
    Gold,
    Platinum,
    Diamond,
    Master,
    Grandmaster,
    Challenger
}
public class User
{

    private string username;
    private string hashPassword;

    public int Id { get; set; }
    public Rank Ranked { get; set; }
    public GameAchievement Achievement { get; set; }
    public int Level { get; set; }
    public float PlayTime { get; set; }
    public long HighScore { get; set; }
    public string HoTen { get; set; }
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; }
    public string sdt { get; set; }
    public DateTime ThoiGianLuuTru { get; set; }

    public string Username
    {
        get => username;
        set => username = value;
    }

    public string Hashpassword
    {
        get => hashPassword;
        set => hashPassword = HashPasswordFunction(value);
    }
    private string HashPasswordFunction(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder builder = new StringBuilder();
            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }
    }
    public User()
    {

    }

    public User(string Username, string Password)
    {
        this.Username = Username;
        this.Hashpassword = Password;
        this.Id = username.GetHashCode();
        this.ThoiGianLuuTru = DateTime.Now;
    }

    public User(string username, string password, string hoten, string sdt, DateTime ngaysinh, string gioitinh)
    {
        this.Username = username;
        this.Hashpassword = password;
        this.HoTen = hoten;
        this.sdt = sdt;
        this.NgaySinh = ngaysinh;
        this.GioiTinh = gioitinh;
        this.Id = username.GetHashCode();
        this.ThoiGianLuuTru = DateTime.Now;
    }

    public User(string username, string password, string hoten, string sdt, DateTime ngaysinh, string gioitinh, Rank Ranked, GameAchievement Achievement, int Level, float PlayTime, long HighScore)
    {
        this.Username = username;
        this.Hashpassword = password;
        this.HoTen = hoten;
        this.sdt = sdt;
        this.NgaySinh = ngaysinh;
        this.GioiTinh = gioitinh;
        this.Id = hash.inthash(username);
        this.Ranked = Ranked;
        this.Achievement = Achievement;
        this.Level = Level;
        this.PlayTime = PlayTime;
        this.HighScore = HighScore;
        this.ThoiGianLuuTru = DateTime.Now;
    }

}
public class hash
{
    public static string stringhash(string s)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(s));
            return Convert.ToBase64String(bytes);
        }
    }

    public static int inthash(string s)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(s));
            return Math.Abs(BitConverter.ToInt32(bytes, 0));
        }
    }
}
