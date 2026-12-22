using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku
{

    public static class Algorithm
    {
        public const string AREA_PRE_FIX = "A_";

        public const string CLO_PRE_FIX = "Col_";

        public const string ROW_PRE_FIX = "Row_";

        public static void GetWholeVals(int len, out HashSet<int> vals)
        {
            vals = new HashSet<int>();
            for (int i = 1; i < (len + 1); i++)
            {
                vals.Add(i);
            }
        }


        public static int CalcAxisOfArea(int index, int squareLen)
        {
            return (index / squareLen);
        }

        /// <summary>
        /// Example: "A_00", "A_02"
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public static string GenerateAreaId(int x, int y, int squareLen)
        {
            return AREA_PRE_FIX + CalcAxisOfArea(x, squareLen).ToString() + CalcAxisOfArea(y, squareLen).ToString();
        }

        /// <summary>
        /// (x,y) -> "xy"
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public static string GenerateEleID(int x, int y)
        {
            return x.ToString() + "_" + y.ToString();
        }

        /// <summary>
        /// "Col_0~8"
        /// </summary>
        /// <param name="x"></param>
        /// <returns></returns>
        public static string GenerateColID(int x)
        {
            return CLO_PRE_FIX + x.ToString();
        }

        /// <summary>
        /// "Row_0~8"
        /// </summary>
        /// <param name="y"></param>
        /// <returns></returns>
        public static string GenerateRowID(int y)
        {
            return ROW_PRE_FIX + y.ToString();
        }

        /// <summary>
        /// Calc Shallow Score by area row col, and set availableValue to element
        /// </summary>
        /// <param name="ArrayLen"></param>
        /// <param name="ele"></param>
        /// <param name="area"></param>
        /// <param name="colValues"></param>
        /// <param name="rowValues"></param>
        /// <returns>true: normal | false: dead end</returns>
        public static Boolean CalcScore(int ArrayLen, ref Element ele, ref AreaSquare area, ref HashSet<int> colValues, ref HashSet<int> rowValues)
        {
            HashSet<int> areaRemains;
            HashSet<int> colRemains;
            HashSet<int> rowRemains;

            HashSet<int> finalRemains;

            int scoreArea = ArrayLen;
            int scoreCol = ArrayLen;
            int scoreRow = ArrayLen;

            // get remaining items of row/col/area
            GetRemainingValues(ArrayLen, area.valuesIncluded, out areaRemains);
            GetRemainingValues(ArrayLen, colValues, out colRemains);
            GetRemainingValues(ArrayLen, rowValues, out rowRemains);

            scoreArea = scoreArea - areaRemains.Count;
            scoreCol = scoreCol - colRemains.Count;
            scoreRow = scoreRow - rowRemains.Count;

            // Filter the area col row, to find a available values set : false <-- has no value to be inputed
            if (true == FilterRemains(areaRemains, colRemains, rowRemains, out finalRemains))
            {
                ele.SetAvailableVals(finalRemains);

                //Debug.WriteLine("[" + ele.x + "," + ele.y + "]" + "'s score:" + ele.GetScore());

                // find the only one value for this cell, then update Dicts of area/col/row
                if (ele.GetScore() == Element.SCORE_MAX)
                {
                    Debug.WriteLine("********************Fixed value @" + ele.coordinateID() + " :" + ele.value);

                    // update area/col/row dicts
                    area.valuesIncluded.Add(ele.value);
                    colValues.Add(ele.value);
                    rowValues.Add(ele.value);
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// get items not in Set:vals(2nd-param)
        /// </summary>
        /// <param name="len"></param>
        /// <param name="vals"></param>
        /// <param name="availableVals"></param>
        public static void GetRemainingValues(int len, HashSet<int> vals, out HashSet<int> availableVals)
        {
            availableVals = new HashSet<int>();

            // 1~9(Dimension)
            for (int i = 1; i < (len + 1); i++)
            {
                // not exists in [vals]
                if (vals.Contains(i) == false)
                {
                    availableVals.Add(i);
                }
            }
        }

        /// <summary>
        /// Filter the area col row, to find a available values set
        /// </summary>
        /// <param name="areaVals"></param>
        /// <param name="colVals"></param>
        /// <param name="rowVals"></param>
        /// <param name="mixedVals"></param>
        /// <returns>false means have no value can be inputed</returns>
        private static Boolean FilterRemains(HashSet<int> areaVals, HashSet<int> colVals, HashSet<int> rowVals, out HashSet<int> mixedVals)
        {
            Boolean bReturn = false; // return value -> false means have no value to input
            mixedVals = new HashSet<int>();
            HashSet<int> firstMixedVals = new HashSet<int>();

            foreach (int a_num in areaVals)
            {
                foreach (int c_num in colVals)
                {
                    if (a_num == c_num)
                    {
                        firstMixedVals.Add(a_num);
                        break;
                    }
                }
            }

            foreach (int fm_num in firstMixedVals)
            {
                foreach (int r_num in rowVals)
                {
                    if (r_num == fm_num)
                    {
                        mixedVals.Add(fm_num);
                        break;
                    }
                }
            }

            if (mixedVals.Count > 0)
            {
                bReturn = true;
            }

            return bReturn;
        }
    }


    /// <summary>
    /// A 3x3 4x4 5x5... area
    /// </summary>
    public class AreaSquare
    {
        public HashSet<int> valuesIncluded { get; set; }

        public string id { get; set; }

        public AreaSquare(string id)
        {
            this.id = id;
            valuesIncluded = new HashSet<int>();
        }

        public AreaSquare(AreaSquare src)
        {
            this.id = src.id;
            this.valuesIncluded = new HashSet<int>(src.valuesIncluded);
        }
    }

    /// <summary>
    /// Element Class
    /// </summary>
    public class Element
    {
        public static int SCORE_FIXED = -1;
        public static int SCORE_DEFAULT = 99;
        public static int SCORE_MAX = 1;

        /// <summary>
        /// Axis X
        /// </summary>
        public int x { get; set; }

        /// <summary>
        /// Axis Y
        /// </summary>
        public int y { get; set; }

        public int value { get; set; }

        public Boolean isFixed { get; set; }

        /// <summary>
        /// square length
        /// </summary>
        public int sqLen { get; set; }

        /// <summary>
        /// fixed:-1
        /// unfixed: 
        /// </summary>
        private int score;

        /// <summary>
        /// Set of Available values
        /// </summary>
        private HashSet<int> availableValues;

        /// <summary>
        /// Coordinate ID ("02")
        /// </summary>
        /// <returns>string</returns>
        public string coordinateID()
        {
            return Algorithm.GenerateEleID(x, y);
        }

        /// <summary>
        /// Area ID ("A_02")
        /// </summary>
        /// <returns>string</returns>
        public string areaID()
        {
            return Algorithm.GenerateAreaId(x, y, sqLen);
        }

        /// <summary>
        /// Set available values, if only 1 value is available then set value
        /// </summary>
        /// <param name="avVals"></param>
        public void SetAvailableVals(HashSet<int> avVals)
        {
            this.availableValues = avVals;
            this.score = avVals.Count;

            if (score == SCORE_MAX)
            {
                // set value and switch to fixed cell
                SetValueWithAvailableValues(0);
            }
        }


        public void SetValueWithAvailableValues(int index)
        {
            this.value = this.availableValues.ElementAt(index);
            this.isFixed = true;
        }

        public void SetCertainValue(int val)
        {
            this.value = val;
            this.isFixed = true;
        }

        public HashSet<int> GetAvValues()
        {
            return availableValues;
        }

        /// <summary>
        /// Get unavailable values set
        /// </summary>
        /// <returns></returns>
        public HashSet<int> GetUnAvValues()
        {
            HashSet<int> unAvValues = new HashSet<int>();
            int wholeLen = this.sqLen * this.sqLen;
            for (int i = 1; i < (wholeLen + 1); i++)
            {
                // not in availabel values set
                if (!availableValues.Contains(i))
                {
                    unAvValues.Add(i);
                }
            }

            return unAvValues;
        }

        public int GetScore()
        {
            return score;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="val"></param>
        public Element(int x, int y, int val, int sqrLen)
        {
            this.x = x;
            this.y = y;
            this.value = val;
            this.sqLen = sqrLen;
            availableValues = new HashSet<int>();

            if (0 == val)
            {   // empty cell
                isFixed = false;
                score = SCORE_DEFAULT;
            }
            else
            {   // fixed cell
                isFixed = true;
                score = SCORE_FIXED;
            }
        }

        /// <summary>
        /// Copy
        /// </summary>
        /// <param name="e"></param>
        public Element(Element e)
        {
            this.x = e.x;
            this.y = e.y;
            this.value = e.value;
            this.sqLen = e.sqLen;
            this.isFixed = e.isFixed;
            this.score = e.GetScore();
            this.availableValues = new HashSet<int>();
            HashSet<int> srcAvSet = e.GetAvValues();
            if (srcAvSet.Count > 0)
            {
                for (int i = 0; i < srcAvSet.Count; i++)
                {
                    this.availableValues.Add(srcAvSet.ElementAt(i));
                }
            }
        }
    }


}
