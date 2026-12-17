// See https://aka.ms/new-console-template for more information

using System.Text.RegularExpressions;

string curloc = Directory.GetCurrentDirectory();
string sorna = "Sorted"; // end dir for sorted files
string dirloc = curloc + '/' + sorna;

if (!dirCheck(dirloc, sorna))
{
    Console.WriteLine("Error: could not find or create dir\nQuitting...");
}

string[] files = Directory.GetFiles(curloc);

Regex typeFind = new Regex("(.+\\.)");
HashSet<string> set = new HashSet<string>();
string type;
string endloc;
string fileName;
foreach (var file in files)
{
    Console.WriteLine("checking " + file + " for file type...");
    
    type = typeFind.Replace(file, "");
    endloc = dirloc + '/' + type + "-files";
    fileName = Path.GetFileName(file);
    
    Console.WriteLine("file location: " + file + "\nend location: " + endloc);
    
    if (!set.Contains(type))
    {
        Console.WriteLine("made dir " + endloc);
        dirCheck(endloc, type);
        set.Add(type);
    }
    
    
    if (!File.Exists(endloc + '/' + fileName))
    {
        Console.WriteLine("moving " + fileName + " to " + endloc);
        File.Move(file, endloc + '/' + fileName);
    }
}

//************************************************************************************************************
bool dirCheck(string dirloc, string dirn)
{
    if (!Directory.Exists(dirloc)) {
        Console.WriteLine(dirn + " does not exist\nCreating " + dirn + " at: \n" + dirloc);
        Directory.CreateDirectory(dirloc);
        
        if (!Directory.Exists(dirloc))
        {
            Console.WriteLine("creation failed");
            return false;
        }
        
        Console.WriteLine("Created " + dirn + " successfully!");
    }
    return true;
}
