using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace DigiCobREST.API_Support_Class
{
    public class Return_message
    {
        public DataSet datareturn(string _ReturnMessage, string _ReturnID, string _ReturnStatus)
        {
            DataSet _ds = new DataSet();
            _ds.Tables.Clear();
            DataTable _dt = new DataTable();
            _dt.Clear();
            _dt.Columns.Add("ReturnMessage");
            _dt.Columns.Add("ReturnID");
            _dt.Columns.Add("ReturnStatus");
            DataRow _dr = _dt.NewRow();
            _dr["ReturnMessage"] = _ReturnMessage;
            _dr["ReturnID"] = _ReturnID;
            _dr["ReturnStatus"] = _ReturnStatus;
            _dt.Rows.Add(_dr);
            _ds.Tables.Add(_dt);
            return _ds;
        }
    }
}