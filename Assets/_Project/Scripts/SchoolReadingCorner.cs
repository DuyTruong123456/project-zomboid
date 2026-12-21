using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int ReadingCornerTracking=12,ReadingMayaId=4,ReadingOpen=1,ReadingGifted=2,ReadingLost=3;
        public int readingCornerStatus,readingCornerBase=-1;
        public Resident ReadingMaya=>camp.people[ReadingMayaId];
        public Settlement ReadingMayaBase=>Base(ReadingMaya.homeId);
        bool ReadingGenuineRescue=>ReadingMaya.joined&&ReadingMaya.aided&&classKey&&
            ByKey(Parcel.School)?.above?.items.Find(o=>o.label=="Class 2B barricade")?.state.locked==false;
        bool ReadingSettled=>ReadingGenuineRescue&&ReadingMaya.hp>0&&!ReadingMaya.team&&!ReadingMaya.escort&&
            !ReadingMaya.ride.Active&&!ReadingMaya.stair.Active&&!ReadingMaya.courier.Active&&!ReadingMaya.courier.HasCargo&&
            ReadingMaya.level==0&&ReadingMayaBase?.claimed==true&&ReadingMaya.Gap(ReadingMayaBase.X,ReadingMayaBase.Z)<18;
        bool ReadingMeetSafe=>ReadingSettled&&health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&
            !Combat&&!ReadingMayaBase.physicalRaid&&ReadingMayaBase.warning<=0&&
            Range(ReadingMaya.x,ReadingMaya.z)<=2.6f&&Clear(X,Z,ReadingMaya.x,ReadingMaya.z)&&!CourierThreat(ReadingMaya.x,ReadingMaya.z,3);
        bool ReadingShelf(Fitting o)=>o.kind==Fixture.Bookcase&&o.label=="Library"&&o.loot==Item.Journal;
        // The three authored library shelves each contain exactly two books.
        // Real successful Take operations already persist the stock/search
        // state; no new cache or fabricated book inventory is introduced.
        public int ReadingRecoveredBooks
        {
            get
            {
                var h=ByKey(Parcel.School);int total=0;if(h==null)return total;
                foreach(var o in h.items)if(ReadingShelf(o)&&o.state.searched)
                    total+=Math.Max(0,Math.Min(2,2-o.state.stock));
                return total;
            }
        }
        public bool ReadingCornerActive=>readingCornerStatus==ReadingOpen&&ReadingMaya.hp>0;
        public bool ReadingCornerReady=>ReadingCornerActive&&ReadingRecoveredBooks>0;
        public string ReadingCornerLabel=>readingCornerStatus switch
        {ReadingOpen=>ReadingCornerReady?"RETURN":"Active",ReadingGifted=>"Book shared",ReadingLost=>"Maya lost",_=>"Unheard"};
        public string ReadingCornerObjective=>!ReadingCornerReady?"Recover a book from Willow library":
            ReadingSettled?"Bring a book to Maya":"Wait for Maya at her settlement";
        public string ReadingCornerInstruction=>readingCornerStatus switch
        {
            ReadingGifted=>"Maya has the book you gave her. She can keep a memory of the school alive at the shelter. No extra supplies were created.",
            ReadingLost=>"Maya did not survive. Her unfinished reading corner is recorded; no book was taken for this request.",
            ReadingOpen=>ReadingCornerReady?
                "Return to Maya when she is safely settled. Hand over one real book from your pack; it stays with her. A spare book is welcome if your recovered copy was lost.":
                "Maya remembers the school library. Search the original Willow library shelves and take at least one actual book. Their supply is finite.",
            _=>"After Maya's actual rescue from Willow Academy, speak to her safely at her settlement to hear this optional request."
        };
        void CheckReadingCorner(bool allowNew=true,bool notify=true)
        {
            if(readingCornerStatus==ReadingOpen)
            {
                if(ReadingMaya.hp<=0)
                {
                    readingCornerStatus=ReadingLost;
                    if(tracking==ReadingCornerTracking)tracking=0;
                    if(notify)LogEntry("Maya's reading corner • Request lost");
                }
                return;
            }
            if(!allowNew||readingCornerStatus!=0||!ReadingMeetSafe)return;
            readingCornerStatus=ReadingOpen;
            if(notify)
            {
                LogEntry("Maya asks for a library book");
                if(noticeTime<=.1f)Tell("Maya asks for a library book");
            }
        }
        public bool TrackReadingCorner()
        {
            if(!ReadingCornerActive)return false;
            tracking=ReadingCornerTracking;pin=-1;ClearGuide();return true;
        }
        public bool ReadingCornerDestination(out float x,out float z)
        {
            x=z=0;if(!ReadingCornerActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            if(ReadingCornerReady)
            {
                if(ReadingSettled){x=ReadingMaya.x;z=ReadingMaya.z;return true;}
                var b=ReadingMayaBase;
                if(b!=null){x=b.GateX;z=b.GateZ;return true;}
                return false;
            }
            var h=ByKey(Parcel.School);Fitting closest=null;float distance=float.MaxValue;
            if(h!=null)foreach(var o in h.items)
            {
                if(!ReadingShelf(o)||o.state.stock<=0||o.state.removed)continue;
                float gap=Range(o.X,o.Z);if(gap>=distance)continue;distance=gap;closest=o;
            }
            if(closest==null)return false;
            x=closest.X;z=closest.Z;return true;
        }
        public string GiveReadingCornerBook()
        {
            CheckReadingCorner(false);
            if(readingCornerStatus==ReadingGifted)return "Maya already received her book";
            if(!ReadingCornerActive)return "No active reading corner request";
            if(!ReadingCornerReady)return "Recover a book from the Willow library first";
            if(!ReadingMeetSafe)return "Meet Maya safely at her settlement";
            if(!bag.Take(Item.Journal))return "Need a book in your pack";
            readingCornerStatus=ReadingGifted;readingCornerBase=ReadingMaya.homeId;
            ReadingMaya.morale=Math.Min(100,ReadingMaya.morale+3);
            if(tracking==ReadingCornerTracking)tracking=0;
            LogEntry("Maya received a real library book • "+ReadingMayaBase.Name);
            LogEntry("Maya hopes the children of Greywood will read again one day.");
            return "Book shared with Maya";
        }
        void RestoreReadingCorner()
        {
            if(readingCornerStatus<0||readingCornerStatus>ReadingLost||readingCornerStatus==ReadingOpen&&!ReadingGenuineRescue)
            {readingCornerStatus=0;readingCornerBase=-1;}
            if(readingCornerStatus!=ReadingGifted||Base(readingCornerBase)==null)readingCornerBase=-1;
            CheckReadingCorner(false,false);
            if(!ReadingCornerActive&&tracking==ReadingCornerTracking)tracking=0;
        }
    }
}
