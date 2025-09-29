using System.Text;
using System.Globalization;

namespace Mp3_Id3v1_tag_reader
{
    public class ID3v1Tag
    {
        //Lengths of the ID3v1Tag data fields in bytes.
        private static byte idTagLength = 3;
        private static byte titleTagLength = 30;
        private static byte artistTagLength = 30;
        private static byte albumTagLength = 30;
        private static byte yearTagLength = 4;
        private static byte commentTagLength = 30;
        private static byte genreTagLength = 1;

        //Genre List
        private enum Genres
        {
            Blues,
            ClassicRock,
            Country,
            Dance,
            Disco,
            Funk,
            Grunge,
            HipHop,
            Jazz,
            Metal,
            NewAge,
            Oldies,
            Other,
            Pop,
            RnB,
            Rap,
            Reggae,
            Rock,
            Techno,
            Industrial,
            Alternative,
            Ska,
            DeathMetal,
            Pranks,
            Soundtrack,
            EuroTechno,
            Ambient,
            TripHop,
            Vocal,
            JazzFunk,
            Fusion,
            Trance,
            Classical,
            Instrumental,
            Acid,
            House,
            Game,
            SoundClip,
            Gospel,
            Noise,
            AlternativeRock,
            Bass,
            Soul,
            Punk,
            Space,
            Meditative,
            InstrumentalPop,
            InstrumentalRock,
            Ethnic,
            Gothic,
            Darkwave,
            TechnoIndustrial,
            Electronic,
            PopFolk,
            Eurodance,
            Dream,
            SouthernRock,
            Comedy,
            Cult,
            Gangsta,
            Top40,
            ChristianRap,
            PopFunk,
            Jungle,
            NativeAmerican,
            Cabaret,
            NewWave,
            Psychedelic,
            Rave,
            Showtunes,
            Trailer,
            LoFi,
            Tribal,
            AcidPunk,
            AcidJazz,
            Polka,
            Retro,
            Musical,
            RocknRoll,
            HardRock,
            //WinAmp Genre Extensions...
            Folk,
            FolkRock,
            NationalFolk,
            Swing,
            FastFusion,
            Bebob,
            Latin,
            Revival,
            Celtic,
            Bluegrass,
            Avantgarde,
            GothicRock,
            ProgressiveRock,
            PsychedelicRock,
            SymphonicRock,
            SlowRock,
            BigBand,
            Chorus,
            EasyListening,
            Acoustic,
            Humour,
            Speech,
            Chanson,
            Opera,
            ChamberMusic,
            Sonata,
            Symphony,
            BootyBass,
            Primus,
            PornGroove,
            Satire,
            SlowJam,
            Club,
            Tango,
            Samba,
            Folklore,
            Ballad,
            PowerBallad,
            RhythmicSoul,
            Freestyle,
            Duet,
            PunkRock,
            DrumSolo,
            ACapella,
            EuroHouse,
            DanceHall,
        }

        //Char arrays for the bytes containing ID3v1Tag data.
        public byte[] Id = new byte[idTagLength];
        public byte[] Title = new byte[titleTagLength];
        public byte[] Artist = new byte[artistTagLength];
        public byte[] Album = new byte[albumTagLength];
        public byte[] Year = new byte[yearTagLength];
        public byte[] Comment = new byte[commentTagLength];
        public byte[] Genre = new byte[genreTagLength];

        public bool IsID3v1Tag() 
        { 
            if (Encoding.Default.GetString(Id).Equals("TAG")) //Decode bytes read from a file to a string.
                return true;
            return false;
        }

        //Convert byte array to numbers.
        public UInt32 ToUInt32(byte[] byteArray) => UInt32.Parse(Convert.ToHexString(byteArray), System.Globalization.NumberStyles.HexNumber);
        public override string ToString()
        {
            StringBuilder tag = new StringBuilder();
            string format = "{0,-30}{1,-30}\n";
            
            tag.AppendFormat(format, "Id:", Encoding.ASCII.GetString(Id));
            tag.AppendFormat(format, "Title:", Encoding.ASCII.GetString(Title));
            tag.AppendFormat(format, "Artist:", Encoding.ASCII.GetString(Artist));
            tag.AppendFormat(format, "Album:", Encoding.ASCII.GetString(Album));
            tag.AppendFormat(format, "Year:", Encoding.ASCII.GetString(Year));
            tag.AppendFormat(format, "Comment:", Encoding.ASCII.GetString(Comment));
            tag.AppendFormat(format, "Genre:", (Genres)ToUInt32(Genre));

            return tag.ToString();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length != 1)
            {
                Console.WriteLine("Usage: Mp3Id3v1TagReader <mp3 file>");
            }
            else if (!File.Exists(args[0]))
            {
                Console.WriteLine($"File '{args[0]}' not found.");
            }
            else if (Path.GetExtension(args[0]).ToLower() != ".mp3")
            {
                Console.WriteLine("The specified file is not an mp3 file.");
            }
            else if (new FileInfo(args[0]).Length < 128)
            {
                Console.WriteLine("The specified file is too small to contain an ID3v1 tag.");
            }
            else
            {

                string fileName = args[0];

                ID3v1Tag tag = new ID3v1Tag();

                //Create a FileStream object with the OpenRead method of File class.
                //That is, open a file in read-only mode.
                using (FileStream file = File.OpenRead(fileName))
                {
                    //Seek 128 bytes from the end of the mp3 file to retrieve the ID3v1 tag data.
                    file.Seek(-128, SeekOrigin.End);
                    //Read bytes from the FileStream to character arrays in the ID3v1Tag object 'tag'.
                    file.Read(tag.Id, 0, tag.Id.Length);
                    file.Read(tag.Title, 0, tag.Title.Length);
                    file.Read(tag.Artist, 0, tag.Artist.Length);
                    file.Read(tag.Album, 0, tag.Album.Length);
                    file.Read(tag.Year, 0, tag.Year.Length);
                    file.Read(tag.Comment, 0, tag.Comment.Length);
                    file.Read(tag.Genre, 0, tag.Genre.Length);
                    //Close the FileStream.
                    file.Close();
                }

                if (tag.IsID3v1Tag())
                {
                    Console.WriteLine("Displaying ID3v1 Tag info...\n");
                    Console.WriteLine(tag.ToString());
                }
                else
                {
                    Console.WriteLine("ID3v1 tag not present in the file.");
                }
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
