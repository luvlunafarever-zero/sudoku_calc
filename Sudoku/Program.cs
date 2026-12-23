using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudoku
{
    public class Program
    {
        #region DEFINES
        private static int UPD_MODE_ADD = 1;
        private static int UPD_MODE_DEL = 2;

        #endregion

        /// <summary>
        /// Main
        /// </summary>
        public static void Main()
        {
            Debug.WriteLine("---------------------START---------------------");
            Program prog = new Program();

            // cells remain empty
            int iUnfixedCellCnt;

            // init scan base_board
            prog.InitBoardScan(out iUnfixedCellCnt);
            Debug.WriteLine("[unfixedCellCnt]:" + iUnfixedCellCnt);

            // print base_board
            prog.PrintBoard(false);

            int iCurMinScore;    // min score of the current scan.
            string sCurMinScoreCellID;    // cell ID of the current min score cell.
            int iLoopCnt = 0;    // score calc loop counter





            while (0 < iUnfixedCellCnt)
            {
                iLoopCnt++;
                Debug.WriteLine("-------------------------------------------------------------[TIME]:" + iLoopCnt + "  [remain cell]:" + iUnfixedCellCnt);
                if (prog.ScanToCalcScores(out iCurMinScore, out sCurMinScoreCellID, out iUnfixedCellCnt))
                {
                    // when have no certain value to input
                    if (1 != iCurMinScore)
                    {
                        // further process still has no certian values
                        if (prog.DoRelatedCalcScores() == 0)
                        {
                            Debug.WriteLine("-------------------------------------------------------------[TRY]@" + sCurMinScoreCellID);
                            // copy current board Dict and add to history records list
                            prog.AddHistoryRecord(sCurMinScoreCellID);
                            // try any of the available values with the minScore cell
                            prog.SetUncertainValue2Cell(sCurMinScoreCellID);
                        }
                    }
                    // print inputed_board
                    prog.PrintBoard(true);
                    Debug.WriteLine("-------------------------------------------------------------[END LOOP]:" + iLoopCnt);
                }
                else
                {
                    // get last record
                    if (prog.LookBack())
                    {
                        string sLastTargetCellId = prog.GetLastTargetCellId();
                        // try any of the available values with the minScore cell
                        prog.SetUncertainValue2Cell(sLastTargetCellId);
                        Debug.WriteLine("-------------------------------------------------------------[TRY]@" + sLastTargetCellId);
                    }
                    else
                    {
                        // no history record to go back
                        Debug.WriteLine("-------------------------------------------------------------[DeadEnd Finally]:" + iLoopCnt);
                        break;
                    }

                }

            }

            // print inputed_board finally
            prog.PrintBoard(true);

            Debug.WriteLine("---------------------END---------------------");
        }

        /// <summary>
        /// Board: 2D Array
        /// </summary>
        public int[,] _boardArray = new int[,] {
            // 196 backward 824 loop
            {0, 0, 0, 0, 0, 0, 4, 3, 0},{0, 8, 0, 0, 0, 0, 0, 7, 0, },{0, 0, 0, 0, 0, 6, 0, 0, 0},{0, 0, 8, 0, 0, 2, 7, 4, 0},{0, 0, 3, 9, 0, 8, 0, 0, 2},{0, 0, 1, 0, 7, 0, 0, 5, 0},{0, 5, 0, 0, 0, 0, 1, 0, 0},{2, 0, 0, 1, 9, 0, 8, 0, 0},{7, 0, 0, 0, 0, 0, 0, 0, 0}
            // 19 backward 119 loop {0, 0, 0, 0, 0, 4, 0, 8, 0},{0, 0, 6, 0, 1, 0, 7, 0, 0, },{0, 4, 0, 3, 0, 0, 0, 0, 5},{0, 0, 5, 2, 0, 0, 0, 0, 3},{0, 0, 0, 0, 7, 0, 1, 0, 0},{9, 0, 0, 0, 0, 5, 0, 0, 0},{7, 0, 0, 0, 0, 3, 5, 0, 0},{0, 3, 0, 8, 0, 0, 0, 2, 0},{0, 0, 9, 0, 6, 0, 0, 0, 0}
            // error {0, 0, 0, 0, 0, 4, 0, 8, 0},{0, 0, 6, 0, 1, 0, 7, 0, 0, },{0, 4, 0, 3, 0, 0, 0, 0, 5},{0, 0, 5, 2, 0, 0, 0, 0, 3},{0, 0, 0, 0, 7, 0, 1, 0, 0},{9, 0, 0, 0, 0, 5, 0, 0, 0},{7, 0, 0, 0, 0, 6, 5, 0, 0},{0, 3, 0, 8, 0, 0, 0, 2, 0},{0, 0, 9, 0, 6, 0, 0, 0, 0}
            // backup example#1 {0, 4, 0, 0, 0, 0, 8, 2, 0},{0, 0, 0, 7, 0, 0, 1, 0, 0, },{0, 0, 9, 3, 0, 1, 0, 0, 0},{0, 0, 2, 0, 0, 0, 0, 3, 8},{0, 0, 0, 6, 0, 0, 0, 7, 1},{1, 6, 0, 0, 0, 0, 0, 0, 0},{7, 0, 6, 0, 0, 0, 0, 0, 0},{0, 0, 0, 0, 6, 7, 4, 0, 0},{0, 9, 0, 0, 3, 2, 0, 0, 0}
             ///*Y| 0  1  2  3  4  5  6  7  8 |      X */
             //   { 0, 0, 0, 7, 4, 8, 0, 6, 5 },  /* 0 */
             //   { 0, 0, 6, 0, 0, 0, 9, 0, 3 },  /* 1 */
             //   { 0, 0, 0, 0, 0, 0, 8, 0, 0 },  /* 2 */
             //   { 0, 4, 0, 0, 8, 0, 0, 1, 0 },  /* 3 */
             //   { 8, 1, 0, 2, 0, 6, 0, 9, 7 },  /* 4 */
             //   { 0, 9, 0, 0, 3, 0, 0, 5, 0 },  /* 5 */
             //   { 0, 0, 2, 0, 0, 0, 0, 0, 0 },  /* 6 */
             //   { 7, 0, 8, 0, 0, 0, 6, 0, 0 },  /* 7 */
             //   { 9, 5, 0, 6, 1, 3, 0, 0, 0 }   /* 8 */
            };

        /// <summary>
        /// Dict of elements in board
        /// </summary>
        public Dictionary<string, Element> _boardDict;

        /// <summary>
        /// Dict of Areas
        /// </summary>
        public Dictionary<string, AreaSquare> _areaDict;

        /// <summary>
        /// Collection of columns
        /// </summary>
        public Dictionary<string, HashSet<int>> _colDict;

        /// <summary>
        /// Collection of rows
        /// </summary>
        public Dictionary<string, HashSet<int>> _rowDict;

        /// <summary>
        /// board length
        /// </summary>
        public int _length;

        /// <summary>
        /// square length
        /// </summary>
        public int _squareLen;

        /// <summary>
        /// debug print flag
        /// </summary>
        private bool _debugPrintOn = false;

        /// <summary>
        /// snapshots list
        /// </summary>
        private LinkedList<CopyRecord> _copyRecords;

        /// <summary>
        /// try value index of available value set
        /// </summary>
        private int _iOffsetIndex;

        /// <summary>
        /// Constructor
        /// </summary>
        public Program()
        {
            _boardDict = new Dictionary<string, Element>();
            _areaDict = new Dictionary<string, AreaSquare>();

            _colDict = new Dictionary<string, HashSet<int>>();
            _rowDict = new Dictionary<string, HashSet<int>>();

            _length = _boardArray.GetLength(0);

            try
            {
                _squareLen = (int)Math.Sqrt(_length);
                if (_length != _squareLen * _squareLen)
                {
                    throw new Exception("Board length is not property");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("*************************Board length is not property [Board-Len]:" + _length);
                Debug.WriteLine("*************************[ex]:" + ex.Message);

                throw ex;
            }

            _copyRecords = new LinkedList<CopyRecord>();
            _iOffsetIndex = 0;



        }

        /// <summary>
        /// Init board by hand declare
        /// </summary>
        public void InitBoardScan(out int unfixedCellCnt)
        {
            unfixedCellCnt = _boardArray.Length;

            // loop rows
            for (int x = 0; x < _boardArray.GetLength(0); x++)
            {
                // row recorder
                HashSet<int> colValues = new HashSet<int>();

                // loop cols
                for (int y = 0; y < _boardArray.GetLength(1); y++)
                {
                    // init element
                    Element ele = new Element(x, y, _boardArray[x, y], _squareLen);

                    // add element to eleDict
                    _boardDict.Add(ele.coordinateID(), ele);

                    // linked area
                    AreaSquare area;

                    // when area already exists
                    if (_areaDict.ContainsKey(ele.areaID()))
                    {
                        // get Area33 from Dict
                        _areaDict.TryGetValue(ele.areaID(), out area);
                    }
                    else
                    {
                        // new an Area and put in Dict
                        area = new AreaSquare(ele.areaID());
                        _areaDict.Add(ele.areaID(), area);
                    }

                    HashSet<int> rowValues;
                    // when 1st in loop
                    if (0 == x)
                    {
                        rowValues = new HashSet<int>();
                    }
                    else
                    {
                        _rowDict.TryGetValue(Algorithm.GenerateRowID(y), out rowValues);
                    }

                    // fixed cell
                    if (ele.isFixed)
                    {
                        unfixedCellCnt--;

                        // add value to current [Area]
                        area.valuesIncluded.Add(ele.value);

                        // add value to [row]
                        rowValues.Add(ele.value);

                        // add value to [col]
                        colValues.Add(ele.value);
                    }

                    if (0 == x)
                    {
                        // add to col collection
                        _rowDict.Add(Algorithm.GenerateRowID(y), rowValues);
                    }
                }

                // add to row collection
                _colDict.Add(Algorithm.GenerateColID(x), colValues);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="minScore"></param>
        /// <param name="targetCellID"></param>
        /// <param name="remainCellCnt"></param>
        /// <returns>true: normal | false: dead end</returns>
        public Boolean ScanToCalcScores(out int minScore, out string targetCellID, out int remainCellCnt)
        {
            Debug.WriteLine("********************************************[ScanToCalcScores] STARTS");
            int iSumScores = 0;
            int iCountUnfixedCells = 0;
            int iMinScore = _length;
            string targetEleID = String.Empty;
            int iCountFixed = 0; // fixed cell counts in one scan
            Boolean bRet = true;

            foreach (KeyValuePair<string, Element> kv in _boardDict)
            {
                Element ele = kv.Value;
                AreaSquare area;
                HashSet<int> rowVals;
                HashSet<int> colVals;

                //Debug.WriteLine(">>>>>>>>>>>>>>>coordinateID:" + ele.coordinateID());
                if (ele.isFixed == false)
                {
                    Boolean resultCalcScore;
                    iCountUnfixedCells++;

                    // prepare area/row/col dicts
                    _areaDict.TryGetValue(ele.areaID(), out area);
                    _rowDict.TryGetValue(Algorithm.GenerateRowID(ele.y), out rowVals);
                    _colDict.TryGetValue(Algorithm.GenerateColID(ele.x), out colVals);

                    // calc score of cell
                    resultCalcScore = Algorithm.CalcScore(_length, ref ele, ref area, ref colVals, ref rowVals);

                    if (true == resultCalcScore)
                    {
                        if (ele.GetScore() == 1)
                        {
                            iCountFixed++;
                        }
                        else
                        {
                            iSumScores = iSumScores + ele.GetScore();
                        }

                        // keep store the min score
                        if (1 != iMinScore && ele.GetScore() < iMinScore)
                        {
                            iMinScore = ele.GetScore();
                            targetEleID = ele.coordinateID();
                        }
                    }
                    else
                    {
                        // can not get a reasonable value
                        Debug.WriteLine("###################################################[DeadEnd] @Cell:" + ele.coordinateID());
                        bRet = false;
                        break; // stop loop
                    }
                }
            }

            Debug.WriteLine("*************************[MinScore]:" + iMinScore);
            Debug.WriteLine("*************************[SumScores]:" + iSumScores);
            Debug.WriteLine("*************************[CellsAreProcessed]:" + iCountUnfixedCells);

            // fallback: every unfixed cell can have the full score (e.g. an empty board),
            // so no cell is lower than the initial min score and targetEleID stays empty.
            // Pick any unfixed cell to guess instead of passing an empty target ID on.
            if (true == bRet && String.IsNullOrEmpty(targetEleID) && 0 < iCountUnfixedCells)
            {
                foreach (KeyValuePair<string, Element> kv in _boardDict)
                {
                    if (kv.Value.isFixed == false)
                    {
                        targetEleID = kv.Value.coordinateID();
                        iMinScore = kv.Value.GetScore();
                        break;
                    }
                }
            }

            minScore = iMinScore;
            targetCellID = targetEleID;
            remainCellCnt = iCountUnfixedCells;
            if (iMinScore == 1)
            {
                remainCellCnt = remainCellCnt - iCountFixed;
            }

            return bRet;
        }

        /// <summary>
        /// Loop all cells and call related cell score calc
        /// </summary>
        /// <returns></returns>
        public int DoRelatedCalcScores()
        {
            int iCntNewFixedCells = 0;
            foreach (KeyValuePair<string, Element> kv in _boardDict)
            {
                Element ele = kv.Value; // current element

                if (ele.isFixed == false)
                {
                    if (CalcByRelatedCells(ele))
                    {
                        Debug.WriteLine("++++++++++++++++++++Related Cell:[" + ele.coordinateID() + "] value:" + ele.value);
                        iCntNewFixedCells++;
                        break;
                    }
                }
            }

            return iCntNewFixedCells;
        }

        /// <summary>
        /// Calc score for related cell of the target cell
        /// by related cells in same row, column, area
        /// </summary>
        /// <param name="ele"></param>
        /// <returns>whether has a certain value</returns>
        public bool CalcByRelatedCells(Element ele)
        {
            //Debug.WriteLine("[CalcByRelatedCells]++++++++++++++++++++++++++++++++++++++++[x]:" + ele.x + " [y]:" + ele.y);
            bool bReturn = false;

            /*----------------------ROW----------------------*/
            // init unavailable values for row
            HashSet<int> rowUnAvValues;
            Algorithm.GetWholeVals(_length, out rowUnAvValues);

            // scan same row
            for (int i = 0; i < _length; i++)
            {
                // when still have values && not = ele itself
                if (rowUnAvValues.Count > 0 && i != ele.x)
                {
                    Element rowCell;
                    _boardDict.TryGetValue(Algorithm.GenerateEleID(i, ele.y), out rowCell);

                    // just processing unfixed cells
                    if (rowCell.isFixed == false)
                    {
                        //Debug.WriteLine("[Row related calc]++++++++++++++++++++++++++++++++++++++++[x]:" + i + " [y]:" + ele.y);
                        // get unavailable values' set for this cell
                        HashSet<int> cellUnAvVals = rowCell.GetUnAvValues();

                        printHashSet(cellUnAvVals);     // debug log

                        // when all values are available, do not filter it
                        if (cellUnAvVals.Count != 0)
                        {
                            FilterUnAvValues(ref rowUnAvValues, cellUnAvVals);
                        }
                    }
                }
            }

            HashSet<int> rowRestrictedValues;
            MixAvailableValues(ele.GetAvValues(), rowUnAvValues, out rowRestrictedValues);

            /*----------------------COLUMN----------------------*/
            // init unavailable values for col
            HashSet<int> colUnAvValues;
            Algorithm.GetWholeVals(_length, out colUnAvValues);

            // scan same col
            for (int i = 0; i < _length; i++)
            {
                // when still have values && not = ele itself
                if (colUnAvValues.Count > 0 && i != ele.y)
                {
                    Element colCell;
                    _boardDict.TryGetValue(Algorithm.GenerateEleID(ele.x, i), out colCell);

                    // just processing unfixed cells
                    if (colCell.isFixed == false)
                    {
                        //Debug.WriteLine("[Col related calc]++++++++++++++++++++++++++++++++++++++++[x]:" + ele.x + " [y]:" + i);
                        // get unavailable values' set for this cell
                        HashSet<int> cellUnAvVals = colCell.GetUnAvValues();

                        printHashSet(cellUnAvVals);     // debug log

                        // when all values are available, do not filter it
                        if (cellUnAvVals.Count != 0)
                        {
                            FilterUnAvValues(ref colUnAvValues, cellUnAvVals);
                        }
                    }
                }
            }

            HashSet<int> colRestrictedValues;
            MixAvailableValues(ele.GetAvValues(), colUnAvValues, out colRestrictedValues);

            /*----------------------AREA----------------------*/
            // init unavailable values for square
            HashSet<int> sqUnAvValues;
            Algorithm.GetWholeVals(_length, out sqUnAvValues);

            int offsetX = ele.x % _squareLen;
            int offsetY = ele.y % _squareLen;

            // scan same area
            for (int i = ele.x - offsetX; i < _squareLen; i++)
            {
                for (int j = ele.y - offsetY; j < _squareLen; j++)
                {
                    if (i == ele.x && j == ele.y)
                    { //except Element itself(x,y) 
                    }
                    else
                    {
                        // when still have values
                        if (sqUnAvValues.Count > 0)
                        {
                            Element areaCell;
                            _boardDict.TryGetValue(Algorithm.GenerateEleID(i, j), out areaCell);

                            // just processing unfixed cells
                            if (areaCell.isFixed == false)
                            {
                                //Debug.WriteLine("[Area related calc]++++++++++++++++++++++++++++++++++++++++[x]:" + i + " [y]:" + j);
                                // get unavailable values' set for this cell
                                HashSet<int> cellUnAvVals = areaCell.GetUnAvValues();

                                printHashSet(cellUnAvVals);     // debug log

                                // when all values are available, do not filter it
                                if (cellUnAvVals.Count != 0)
                                {
                                    FilterUnAvValues(ref sqUnAvValues, cellUnAvVals);
                                }
                            }
                        }
                    }
                }
            }

            HashSet<int> areaRestrictedValues;
            MixAvailableValues(ele.GetAvValues(), sqUnAvValues, out areaRestrictedValues);

            /*---------------------Calculate Score-----------------------*/
            if (rowRestrictedValues.Count == 1)
            {
                SetCertainValueByVal(ele, rowRestrictedValues.ElementAt(0));
                bReturn = true;
            }
            else if (colRestrictedValues.Count == 1)
            {
                SetCertainValueByVal(ele, colRestrictedValues.ElementAt(0));
                bReturn = true;
            }
            else if (areaRestrictedValues.Count == 1)
            {
                SetCertainValueByVal(ele, areaRestrictedValues.ElementAt(0));
                bReturn = true;
            }

            return bReturn;
        }

        /// <summary>
        /// Remove items that not in 2nd-param
        /// </summary>
        /// <param name="baseSet"></param>
        /// <param name="cellSet"></param>
        private void FilterUnAvValues(ref HashSet<int> baseSet, HashSet<int> cellSet)
        {
            if (baseSet.Count != 0 && cellSet.Count != 0)
            {
                // get a copy array of baseSet
                int[] lastArray = new int[baseSet.Count];
                baseSet.CopyTo(lastArray);

                // loop the array
                foreach (int val in lastArray)
                {
                    if (!cellSet.Contains(val))
                    {
                        baseSet.Remove(val);
                    }
                }
            }
        }

        /// <summary>
        /// Filter all items that both sets have.
        /// </summary>
        /// <param name="originSet"></param>
        /// <param name="restrictSet"></param>
        /// <param name="resultSet"></param>
        private void MixAvailableValues(HashSet<int> originSet, HashSet<int> restrictSet, out HashSet<int> resultSet)
        {
            resultSet = new HashSet<int>();
            foreach (int v in originSet)
            {
                if (restrictSet.Contains(v))
                {
                    resultSet.Add(v);
                }
            }
        }

        public void SetUncertainValue2Cell(string eleID)
        {
            Element ele;
            if (String.IsNullOrEmpty(eleID) || !_boardDict.TryGetValue(eleID, out ele))
            {
                throw new InvalidOperationException("No valid target cell: [" + eleID + "]");
            }

            ele.SetValueWithAvailableValues(_iOffsetIndex);
            Debug.WriteLine("+++++++++++++++++++++++++++++TRY value:" + ele.value);
            UpdateRowColAreaInfoByElement(ele, UPD_MODE_ADD);
        }

        public void SetCertainValueByVal(Element ele, int val)
        {
            ele.SetCertainValue(val);

            UpdateRowColAreaInfoByElement(ele, UPD_MODE_ADD);
        }

        /// <summary>
        /// Update Row Col Area Infos
        /// </summary>
        /// <param name="ele"></param>
        /// <param name="iUpdMode"></param>
        private void UpdateRowColAreaInfoByElement(Element ele, int iUpdMode)
        {
            AreaSquare area;
            HashSet<int> rowVals;
            HashSet<int> colVals;

            // prepare area/row/col dicts
            _areaDict.TryGetValue(ele.areaID(), out area);
            _rowDict.TryGetValue(Algorithm.GenerateRowID(ele.y), out rowVals);
            _colDict.TryGetValue(Algorithm.GenerateColID(ele.x), out colVals);

            if (iUpdMode == UPD_MODE_ADD)
            {
                // add
                area.valuesIncluded.Add(ele.value);
                colVals.Add(ele.value);
                rowVals.Add(ele.value);
            }
            else if (iUpdMode == UPD_MODE_DEL)
            {
                // del
                area.valuesIncluded.Remove(ele.value);
                colVals.Remove(ele.value);
                rowVals.Remove(ele.value);
            }
        }

        /// <summary>
        /// Add snapshot to history record
        /// </summary>
        /// <param name="id"></param>
        public void AddHistoryRecord(string id)
        {
            if (String.IsNullOrEmpty(id) || !_boardDict.ContainsKey(id))
            {
                throw new InvalidOperationException("No valid target cell: [" + id + "]");
            }

            CopyRecord cpyRecord = new CopyRecord(_boardDict, _areaDict, _rowDict, _colDict, id);
            _copyRecords.AddLast(cpyRecord);
            _iOffsetIndex = 0;  //reset offset index
        }

        /// <summary>
        /// Find last usable snapshot
        /// </summary>
        /// <returns>true: can get last data | false: can not get last data</returns>
        public bool LookBack()
        {
            Debug.WriteLine("+++++++++++++++++++++++++++++[LookBack] IN...[COPY RECORDS CNT]:" + _copyRecords.Count);
            bool bReturn = false;
            // has last copy data?
            if (_copyRecords.Count > 0)
            {
                CopyRecord lastCopy = _copyRecords.Last();
                Element ele;
                lastCopy.copyBoard.TryGetValue(lastCopy.eleId, out ele);

                // when last time's index = max value
                if (ele.GetAvValues().Count - 1 == lastCopy.round)
                {
                    // remove this one and look backward again
                    _copyRecords.RemoveLast();
                    bReturn = LookBack();
                }
                else
                {
                    // when index < max value
                    // round++ & update offset index
                    lastCopy.NextRound();
                    _iOffsetIndex = lastCopy.round;

                    Debug.WriteLine("+++++++++++++++++++++++++++++[lastCopy.eleId]:" + lastCopy.eleId + " [offset idx]:" + _iOffsetIndex);

                    // replace [_boardDict|_rowDict|_colDict|_areaDict] to back to snapshot
                    _boardDict.Clear();
                    _rowDict.Clear();
                    _colDict.Clear();
                    _areaDict.Clear();

                    CopyBoard(lastCopy.copyBoard, out _boardDict);
                    CopyRowCol(lastCopy.copyRowDict, out _rowDict);
                    CopyRowCol(lastCopy.copyColDict, out _colDict);
                    CopyArea(lastCopy.copyAreaDict, out _areaDict);

                    bReturn = true;
                }
            }
            return bReturn;
        }

        public string GetLastTargetCellId()
        {
            CopyRecord lastCopy = _copyRecords.Last();
            return lastCopy.eleId;
        }

        #region Copy Utilities
        public static void CopyBoard(Dictionary<string, Element> srcBoard, out Dictionary<string, Element> newBoard)
        {
            newBoard = new Dictionary<string, Element>();
            foreach (KeyValuePair<string, Element> kv in srcBoard)
            {
                Element srcEle = kv.Value;
                newBoard.Add(kv.Key, new Element(srcEle));
            }
        }

        public static void CopyRowCol(Dictionary<string, HashSet<int>> srcDict, out Dictionary<string, HashSet<int>> newDict)
        {
            newDict = new Dictionary<string, HashSet<int>>();
            foreach (KeyValuePair<string, HashSet<int>> kv in srcDict)
            {
                HashSet<int> srcSet = kv.Value;
                newDict.Add(kv.Key, new HashSet<int>(srcSet));
            }
        }

        public static void CopyArea(Dictionary<string, AreaSquare> srcDict, out Dictionary<string, AreaSquare> newDict)
        {
            newDict = new Dictionary<string, AreaSquare>();
            foreach (KeyValuePair<string, AreaSquare> kv in srcDict)
            {
                AreaSquare area = kv.Value;
                newDict.Add(kv.Key, new AreaSquare(area));
            }
        }
        #endregion

        #region Printf
        /// <summary>
        /// Print board info
        /// </summary>
        /// <param name="isDraft">false:base_board</param>
        public void PrintBoard(Boolean isDraft)
        {

            // loop rows
            for (int y = _boardArray.GetLength(1) - 1; y >= 0; y--)
            {
                // print row number
                Debug.Write("    [" + y + "]| ");

                // loop cols
                for (int x = 0; x < _boardArray.GetLength(0); x++)
                {
                    if (x > 0 && 0 == x % _squareLen)
                    {
                        Debug.Write("| ");
                    }
                    else if (x > 0 && x != (_boardArray.GetLength(0)))
                    {
                        Debug.Write(", ");
                    }

                    if (isDraft)
                    {
                        // print from draft_board
                        Element ele;
                        _boardDict.TryGetValue(Algorithm.GenerateEleID(x, y), out ele);
                        Debug.Write(ele.value);
                    }
                    else
                    {
                        // print from base board
                        Debug.Write(_boardArray[x, y]);
                    }
                }
                Debug.WriteLine("");
                // every 3th line add one seperator line
                if (0 == y % _squareLen)
                {
                    Debug.WriteLine("       ---------------------------");
                }
            }

            // print axis x
            Debug.Write(" Axis:X|");

            for (int x = 0; x < _boardArray.GetLength(0); x++)
            {
                Debug.Write(String.Format("[{0}]", x));
            }

            Debug.WriteLine("");

        }

        /// <summary>
        /// Print Hash Set （Debug Only）
        /// </summary>
        /// <param name="targetSet"></param>
        private void printHashSet(HashSet<int> targetSet)
        {
            if (_debugPrintOn == true)
            {
                Debug.Write("++++++++++++++++++++++++++++++++++++++++[can not use]:");
                foreach (int v in targetSet)
                {
                    Debug.Write(v + "|");
                }
                Debug.WriteLine("");
            }
        }
        #endregion

        #region Snapshot class CopyRecord
        /// <summary>
        /// Snapshot of board area row col elementId offsetIndex
        /// </summary>
        public class CopyRecord
        {
            public string eleId { get; set; }

            public int round { get; set; }

            /// <summary>
            /// Dict board
            /// </summary>
            public Dictionary<string, Element> copyBoard;

            /// <summary>
            /// Dict of Areas
            /// </summary>
            public Dictionary<string, AreaSquare> copyAreaDict;

            /// <summary>
            /// Collection of columns
            /// </summary>
            public Dictionary<string, HashSet<int>> copyColDict;

            /// <summary>
            /// Collection of rows
            /// </summary>
            public Dictionary<string, HashSet<int>> copyRowDict;

            public CopyRecord(Dictionary<string, Element> srcBoard, Dictionary<string, AreaSquare> srcArea, Dictionary<string, HashSet<int>> srcRow, Dictionary<string, HashSet<int>> srcCol, string id)
            {
                this.round = 0;
                this.eleId = id;

                CopyBoard(srcBoard, out copyBoard);
                CopyRowCol(srcRow, out copyRowDict);
                CopyRowCol(srcCol, out copyColDict);
                CopyArea(srcArea, out copyAreaDict);

            }

            public void NextRound()
            {
                this.round = this.round + 1;
            }
        }
        #endregion
    }
}
