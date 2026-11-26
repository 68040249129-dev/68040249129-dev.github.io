// Main C# Application
Console.Clear();
Console.WriteLine("Welcome to my first C# application!");
Console.WriteLine("------------------------------");
Console.WriteLine("โปรแกรมแนะนำตัวเอง");
Console.Write("โปรดกรอกชื่อของคุณ: ");
string name = Console.ReadLine();
Console.WriteLine("สวัสดี, " + name + "!");
Console.WriteLine("------------------------------");
Console.WriteLine("ขอบคุณที่ใช้โปรแกรมของฉัน!");

// ทดสอบสร้าง Function
string strLine(string strInput, int n)
{
    string strOutput = "";
    for (int i = 0; i < n; i++)
    {
        strOutput += strInput;
    }
    return strOutput + "\n";
}