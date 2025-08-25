using IronOcr;

class Program
{
    static void Main(string[] args)
    {
        string dirPath = @"D:\MNT ( MBL )\Dot Net\ImageToTextFileWithIronOcrMyanmarCaseSessions";

        string image = "\\" + "3.jpg";


        var ocr = new IronTesseract();
        ocr.Language = OcrLanguage.Myanmar;

        using (var input = new OcrInput(dirPath+image))
        {
            var result = ocr.Read(input);

            //Write result to console
            Console.WriteLine("Extracted Text:");
            Console.WriteLine(result.Text);

            //Save to text file
            File.WriteAllText(dirPath + image + ".txt", result.Text);

            Console.WriteLine($"\nText successfully saved to: {dirPath + image + ".txt"}");
        }
    }
}

