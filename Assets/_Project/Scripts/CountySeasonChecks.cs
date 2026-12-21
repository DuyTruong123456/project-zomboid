using System;
namespace Greywood
{
    public static class CountySeasonChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("County seasons: "+why);}
        public static Expedition Outside(int day,float minute)
        {
            var g=new Expedition{X=-90,Z=49,CameraX=-90,CameraZ=49,day=day,minutes=minute,scares=false,silence=999};
            for(int i=0;i<9;i++)g.explored.Add(i);
            g.enemies.Clear();g.Refresh(true);g.Travel(0);g.Plant();
            Need(!g.RainCover&&!g.ShoreWading,"real exposed free county location");
            return g;
        }
        public static int BonusDay(out int bonus)
        {
            for(int d=50;d<180;d++)
            {
                bonus=CountySeasons.ExtraRainBlock(d);
                if(bonus>=0&&bonus<9&&!WeatherCalendar.LegacyRainBlock(d,bonus+1))return d;
            }
            bonus=-1;throw new Exception("County seasons: no seasonal bonus period");
        }
        public static int DryWinterNight()
        {
            for(int d=110;d<170;d++)if(CountySeasons.Date(d).Season==CountySeason.Winter&&!WeatherCalendar.Raining(d,10))return d;
            throw new Exception("County seasons: no dry winter night");
        }
        public static void Run()
        {
            var date=CountySeasons.Date(1);Need(date.Numeric=="18/08"&&date.Year==1&&date.Season==CountySeason.Summer,"day one late summer calendar");
            date=CountySeasons.Date(15);Need(date.Numeric=="01/09"&&date.Season==CountySeason.Autumn,"actual next month boundary");
            date=CountySeasons.Date(106);Need(date.Numeric=="01/12"&&date.Season==CountySeason.Winter,"winter begins at December");
            date=CountySeasons.Date(137);Need(date.Numeric=="01/01"&&date.Year==2,"calendar year rollover");
            date=CountySeasons.Date(196);Need(date.Numeric=="01/03"&&date.Season==CountySeason.Spring,"spring calendar boundary");
            date=CountySeasons.Date(366);Need(date.Numeric=="18/08"&&date.Year==2,"fixed full year");
            Need(CountySeasons.Date(int.MaxValue).Year>1&&CountySeasons.Date(-5).Numeric=="18/08","bounded legacy date arithmetic");
            for(int d=1;d<=14;d++)for(int b=0;b<10;b++)
                Need(WeatherCalendar.RainBlock(d,b)==((d*7+b)%4==2)&&CountySeasons.ColdLoad(d)==0,"all original first fortnight windows unchanged");
            int added=0;
            for(int d=1;d<=730;d++)
            {
                int extra=0,wet=0;
                for(int b=0;b<10;b++)
                {
                    bool legacy=WeatherCalendar.LegacyRainBlock(d,b),rain=WeatherCalendar.RainBlock(d,b);
                    Need(!legacy||rain,"legacy mission rainfall never removed");
                    if(rain)wet++;if(rain&&!legacy)extra++;
                }
                Need(extra<=1&&wet<=4,"bounded extra wet block leaves dry travel windows");
                if(CountySeasons.Date(d).Season==CountySeason.Summer)Need(extra==0,"summer legacy rainfall unchanged");
                added+=extra;
                Need(CountySeasons.ColdLoad(d)>=0&&CountySeasons.ColdLoad(d)<=1.001f&&
                    Math.Abs(CountySeasons.ColdLoad(d+1)-CountySeasons.ColdLoad(d))<.025f,"gradual coolness, no abrupt seasonal penalty");
            }
            Need(added>35&&added<350,"meaningful but modest seasonal rainfall");
            int day=BonusDay(out int block);
            var g=Outside(day,block*150+10);g.transmitted=true;
            Need(g.Raining&&!WeatherCalendar.LegacyRainBlock(day,block)&&g.TryWeatherOutlook(out var rows)&&rows[0].Rain,"actual seasonal extra rainfall appears in real radio forecast");
            float pond=g.pondLevel;g.Advance(25);
            Need(g.wetness>8&&g.pondLevel>pond,"actual seasonal rain wets player and raises existing pond");
            g.minutes=(block+1)*150+10;
            Need(!g.Raining&&StreetWeatherAppearance.Condition(g)==StreetSurfaceCondition.Damp,"seasonal rain also produces actual residual damp street");
            foreach(int d in new[]{14,105,136,195,287,365})
            {
                var outlook=WeatherCalendar.Outlook(d,1430);
                Need(outlook[0].StartDay==d&&outlook[outlook.Count-1].EndDay==d+1&&
                    outlook[outlook.Count-1].End-outlook[0].Start==360,"exact forecast across month/season/year rollover");
                foreach(var period in outlook)
                {
                    for(long t=period.Start;t<period.End;t++)
                        Need(WeatherCalendar.Raining(1+(int)(t/1440),(int)(t%1440))==period.Rain,"forecast every minute equals actual calendar");
                }
            }
            g=Outside(14,1438);g.Advance(3);
            Need(g.day==15&&g.CalendarDate.Numeric=="01/09"&&g.CalendarSeason=="Autumn","actual clock advances calendar without separate mutable date");
            int winter=DryWinterNight();
            var bare=Outside(winter,10);var coat=Outside(winter,10);coat.gear[1]=(int)Item.Coat+1;
            var early=Outside(1,10);var roof=new Expedition{X=0,Z=0,day=winter,minutes=10,scares=false,silence=999};roof.Refresh(true);roof.Travel(0);
            Need(roof.RainCover&&!bare.Raining&&!early.Raining,"dry nights and actual shelter");
            bare.Advance(30);coat.Advance(30);early.Advance(30);roof.Advance(30);
            Need(bare.chill>2&&coat.chill<bare.chill&&early.chill==0&&roof.chill==0&&bare.health==100,"gradual winter outdoor night chill, coat/shelter protect, no invented health damage");
            var whole=Outside(136,1438);var little=Outside(136,1438);whole.Advance(22);
            for(int i=0;i<22;i++)little.Advance(1);
            Need(whole.day==little.day&&whole.CalendarDate.Numeric==little.CalendarDate.Numeric&&Math.Abs(whole.pondLevel-little.pondLevel)<.01f&&
                Math.Abs(whole.wetness-little.wetness)<.05f&&Math.Abs(whole.chill-little.chill)<1.0f,"time skip and short clock steps agree across year boundary");
            Console.WriteLine("County seasons: persistent survival-day calendar, legacy fortnight, bounded seasonal wet windows, exact forecast, actual pond/street/wetness, protected winter chill and time-skip consistency passed");
        }
    }
}
