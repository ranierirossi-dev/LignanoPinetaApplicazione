using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DrBeachAdmin
{
    public static class EstensioneDataGridView
    {
        public static void CopyToClip(this DataGridView grid)
        {
            DataObject d = grid.GetClipboardContent();
            Clipboard.SetDataObject(d);
        }

        public static void PasteFromClipboard(this DataGridView grid)
        {
            try
            {
                string s = Clipboard.GetText();
                string[] lines = s.Split('\n');
                int iFail = 0, iRow = grid.CurrentCell.RowIndex;
                int iCol = grid.CurrentCell.ColumnIndex;
                DataGridViewCell oCell;
                foreach (string line in lines)
                {
                    if (iRow < grid.RowCount && line.Length > 0)
                    {
                        string[] sCells = line.Split('\t');
                        for (int i = 0; i < sCells.GetLength(0); ++i)
                        {
                            if (iCol + i < grid.ColumnCount)
                            {
                                oCell = grid[iCol + i, iRow];
                                if (!oCell.ReadOnly)
                                {
                                    //if (oCell.Value.ToString() != sCells[i])
                                    //{
                                    oCell.Value = Convert.ChangeType(sCells[i], oCell.ValueType);
                                    oCell.Style.BackColor = Color.Tomato;
                                    //}
                                    //else
                                    //    iFail++;//only traps a fail if the data has changed and you are pasting into a read only cell
                                }
                            }
                            else
                            { break; }
                        }
                        iRow++;
                    }
                    else
                    { break; }
                    if (iFail > 0)
                        MessageBox.Show(string.Format("{0} updates failed due to read only column setting", iFail));
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("The data you pasted is in the wrong format for the cell");
                return;
            }
        }


    }
}
