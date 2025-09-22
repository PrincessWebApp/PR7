using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mylibrary;

namespace Mylibrary
{
    public class Builder
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roomWidth"></param>
        /// <param name="roomLength"></param>
        /// <param name="roomHeight"></param>
        /// <param name="windowWidth"></param>
        /// <param name="windowHeight"></param>
        /// <param name="doorWidth"></param>
        /// <param name="doorHeight"></param>
        /// <param name="wallpaperWidth"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public int PasteWallpaper(double roomWidth, double roomLength, double roomHeight,
                                double windowWidth, double windowHeight,
                                double doorWidth, double doorHeight,
                                double wallpaperWidth)
        {
            if (roomWidth <= 0 || roomLength <= 0 || roomHeight <= 0 ||
                windowWidth < 0 || windowHeight < 0 ||
                doorWidth < 0 || doorHeight < 0 ||
                (wallpaperWidth != 0.5 && wallpaperWidth != 1.0))
            {
                throw new ArgumentException("Некорректные входные параметры");
            }

            double perimeter = 2 * (roomWidth + roomLength);
            double wallsArea = perimeter * roomHeight;
            double windowsDoorsArea = (windowWidth * windowHeight) + (doorWidth * doorHeight);
            double totalWallsArea = wallsArea - windowsDoorsArea;

            if (totalWallsArea <= 0)
            {
                throw new ArgumentException("Площадь стен после вычета окон и дверей должна быть положительной");
            }

            double rollArea = 10.5 * wallpaperWidth;

            double rollsNeeded = totalWallsArea / rollArea * 1.1;

            return (int)Math.Ceiling(rollsNeeded);
        }
            /// <summary>
            /// 
            /// </summary>
            /// <param name="roomWidth"></param>
            /// <param name="roomLength"></param>
            /// <param name="linoleumWidth"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentException"></exception>
            public double LayLinoleum(double roomWidth, double roomLength, double linoleumWidth)
            {
                if (roomWidth <= 0 || roomLength <= 0)
                {
                    throw new ArgumentException("Ширина и длина комнаты должны быть положительными");
                }

                double[] allowedWidths = { 2.0, 2.5, 3.0, 3.5 };
                if (Array.IndexOf(allowedWidths, linoleumWidth) == -1)
                {
                    throw new ArgumentException("Ширина линолеума должна быть 2, 2.5, 3 или 3.5 метра");
                }

                // Расчет количества полос линолеума
                double stripsNeeded = Math.Ceiling(roomWidth / linoleumWidth);

                // Расчет общего метража с запасом 5%
                double totalMeters = stripsNeeded * roomLength * 1.05;

                return Math.Round(totalMeters, 2);
            }
            /// <summary>
            /// 
            /// </summary>
            /// <param name="roomWidth"></param>
            /// <param name="roomLength"></param>
            /// <param name="paintConsumption"></param>
            /// <param name="canVolume"></param>
            /// <returns></returns>
            /// <exception cref="ArgumentException"></exception>
            public int CeilingPainting(double roomWidth, double roomLength,
                                     double paintConsumption, double canVolume)
            {
                if (roomWidth <= 0 || roomLength <= 0 || paintConsumption <= 0 || canVolume <= 0)
                {
                    throw new ArgumentException("Все параметры должны быть положительными");
                }

                double ceilingArea = roomWidth * roomLength;

                double totalPaintNeeded = ceilingArea * paintConsumption * 1.15;

                double cansNeeded = totalPaintNeeded / canVolume;

                return (int)Math.Ceiling(cansNeeded);
            }        
    }
}