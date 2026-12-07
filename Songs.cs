using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Group1__INF164
{
    public class Songs
    {
        // data members and properties
        public string mName { get; set; }
        public string mArtist { get; set; }
        public string mAlbum { get; set; }
        public string mGenre { get; set; }
        public string mFilePath { get; set; }
        public int mPlayCount { get; set; }
        public double mDuration { get; set;  }

        // constructor
        public Songs(string name, string artist, string album, string genre, string filePath,int playCount=0, double duration=0)
        {
            mName = name;
            mArtist = artist;
            mAlbum = album;
            mGenre = genre;
            mFilePath = filePath;
            mPlayCount = playCount;
            mDuration = duration;
        }

        //override ToSting so it can display relevant information about the string
        //$"{}" syntax builds a formatting string using property values by combining attributes
        public override string ToString()
        {
            return $"{mName} - {mArtist} ({mAlbum}, {mGenre})";
        }
    }
}
