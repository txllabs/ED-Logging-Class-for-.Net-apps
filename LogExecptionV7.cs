using System;
using System.Data;
using System.Data.SqlClient;
using TXLLabs.BusinessRules.CoreLibraryII;
using TXLLabs.BusinessRules.CoreLibrary.StringHandlingStuff;

namespace TXLLabs.BusinessRules.Logging
{




    public class LogExecptionV7 : IDisposable
    {


        string _ConnectionString = string.Empty;
        StringStuff objSS = new StringStuff();

        // StringExt t = new StringExt();


        string _spLOGED = "sp_c3_ed_add";


        private bool _iSet = false;
        private bool _FailOver = false;

        private bool _MLOG = false;

        private string _ipAddress = string.Empty;
        private string _AppPath = string.Empty;
        private string _AppName = string.Empty;
        private string _HostName = string.Empty;

        private string _PreFixx = "TXL_ED_LOGv7";
        private string _StackTracePreFixx = "TXL_ST_LOGv7";
        private string _StackTrace = string.Empty;

        int _MAX_LENGHT = 2000;

        ~LogExecptionV7()
        {
            Dispose(false);
        }


        public LogExecptionV7(string ipAddress, string AppPath, string AppName, string HostName)
        {

            _ipAddress = ipAddress;
            _AppPath = AppPath;
            _AppName = AppName;
            _HostName = HostName;
            _iSet = true;
            _PreFixx = _PreFixx + "|" + _HostName + "|" + _AppName + "|" + _AppPath + "|" + _ipAddress + "|";

        }

        public LogExecptionV7()
        {
            try
            {
                using (MachineID g = new MachineID())
                {

                    _AppPath = g.GetExecutingAssemblyPath;
                    _HostName = g.GetHostName;
                    _ipAddress = g.GetIPAddress;
                }
                _PreFixx = _PreFixx + "|" + _HostName + "|" + _AppName + "|" + _AppPath + "|" + _ipAddress + "|";
                _iSet = true;
            }
            catch (Exception ex)
            {

                using (LogToEventLog el = new LogToEventLog())
                {
                    el.WriteEventError("Log to ED Failed constructor  LogExecptionV7()", 1, ex.Message);

                }
                _iSet = false;

            }
        }



        public LogExecptionV7(string AppName)
        {
            try
            {
                //using (MachineID g = new MachineID())
                //{

                //    _AppPath = g.GetExecutingAssemblyPath;
                //    _HostName = g.GetHostName;
                //    _ipAddress = g.GetIPAddress;
                //}
                _PreFixx = _PreFixx + "|" + _HostName + "|" + AppName + "|" + _AppPath + "|" + _ipAddress + "|";
                _iSet = true;
            }
            catch (Exception ex)
            {

                using (LogToEventLog el = new LogToEventLog())
                {
                    el.WriteEventError("Log to ED Failed constructor LogExecptionV7(string AppName)", 1, ex.Message);

                }
                _iSet = false;

            }
        }

        bool _disposed;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }


        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // free other managed objects that implement
                // IDisposable only
            }

            // release any unmanaged objects
            // set the object references to null

            _disposed = true;
        }


        public string ConnectionString
        {

            set
            {

                _ConnectionString = value;
            }
        }

        public bool FailOver
        {

            set
            {

                _FailOver = value;
            }
        }


        public bool MLOG_WRITE
        {

            set
            {

                _MLOG = value;
            }
        }
        public string spLOGED
        {

            set
            {

                _spLOGED = value;
            }
        }


        /// <summary>
        /// Quick Log ex.message, ex.messages0urce , Function Name
        /// </summary>
        /// <remarks>Quick log</remarks>
        public int ExceptionDetails(string ReferenceID, string exMessage, string exStackTrace, string _ExceptionProcedure)
        {

            int r = -1;


            try
            {

                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = _ExceptionProcedure;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = exMessage;
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + exStackTrace;
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }



            catch (Exception ex)
            {
                r = -1;

                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, ex.Message);

                    }
                }
            }

            return r;
        }



        /// <summary>
        /// Full Log
        /// </summary>
        /// <remarks>Full log - this fills out every thing</remarks>
        public int ExceptionDetailsEX(string ReferenceID, string exMessage, string exStackTrace,
       string FunctionNameOrModule, string _ExceptionProcedure, int User_ID, string _ExceptionPage)
        {



            int r = -1;


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = FunctionNameOrModule;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = _ExceptionPage;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = User_ID;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = _ExceptionProcedure;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = exMessage;
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + exStackTrace;
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;

                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }

            catch (Exception ex)
            {
                r = -1;


                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, ex.Message);

                    }
                }
            }

            return r;


        }

        /// <summary>
        /// Full Log
        /// </summary>
        /// <remarks>Full log - this fills out every thing</remarks>
        public int ExceptionDetails(string ReferenceID, string exMessage, string exStackTrace,
       string FunctionNameOrModule, string _ExceptionProcedure, int User_ID, string _ExceptionPage)
        {



            int r = -1;


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = FunctionNameOrModule;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = _ExceptionPage;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = User_ID;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = _ExceptionProcedure;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = exMessage;
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + exStackTrace;
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }


            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, ex.Message);

                    }
                }
            }

            return r;


        }


        /// <summary>
        ///  ExceptionDetails Generic
        /// </summary>
        /// <remarks>Logs a message</remarks>
        public int ExceptionDetailsMetrics(string _ReferenceID, string _exMessage)
        {



            int r = -1;


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + _exMessage;
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, _PreFixx + _exMessage);

                    }
                }
            }
            finally
            {

            }
            //
            return r;



        }


        /// <summary>
        ///  ExceptionDetails Generic
        /// </summary>
        /// <remarks>Logs a message</remarks>
        public int ExceptionDetails(string _ReferenceID, string _exMessage)
        {



            int r = -1;


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _exMessage;
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx;
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }


            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + _exMessage));

                    }
                }
            }

            return r;



        }


        /// <summary>
        ///  ExceptionDetails Generic with  execption parse
        /// </summary>
        /// <remarks>Logs a message</remarks>
        public int ExceptionDetails(string CONSOLE_NAME, string CLASS_NAME, string FUNCTION_NAME, string MSG, Exception exD)
        {


            int r = -1;
            try
            {
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = MSG;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = CLASS_NAME;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = FUNCTION_NAME;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = 1;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exD.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exD.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = Convert.ToString(_PreFixx + exD.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }

            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }

            return r;



        }


        /// <summary>
        ///  ExceptionDetails Generic with  execption parse
        /// </summary>
        /// <remarks>Logs a message</remarks>
        public int ExceptionDetails(string _ReferenceID, Exception exD, string Message)
        {

            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exD);
                _StackTracePreFixx = p.ReturnString;
            }
            int r = -1;
            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = Convert.ToString(Message);
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exD.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exD.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exD.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;



                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }


            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }

            return r;



        }




        /// <summary>
        ///  ExceptionDetails Generic
        /// </summary>
        /// <remarks>Logs a message</remarks>
        public int ExceptionDetails(string _ReferenceID, string _ReferenceCode, string _exMessage, int LineNumber)
        {



            int r = -1;


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = _ReferenceCode;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = Convert.ToString(LineNumber);
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _exMessage;
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx;
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }

            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }

            return r;



        }


        /// <summary>
        ///  ExceptionDetails Generic
        /// </summary>
        /// <remarks>Logs a message</remarks>
        public int ExceptionDetails(string _ReferenceID, string _ReferenceCode, string _exMessage, int ThreadID, int LineNumber)
        {



            int r = -1;


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = _ReferenceCode;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = Convert.ToString(ThreadID);
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = LineNumber;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _exMessage;
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx;
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }

            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }

            return r;



        }

        /// <summary>
        ///  System.ArgumentOutOfRangeException Details just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, System.ArgumentOutOfRangeException exORE)
        {
            int r = -1;


            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exORE);
                _StackTracePreFixx = p.ReturnString;
            }

            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = Convert.ToString(exORE.TargetSite);
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = 0;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exORE.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exORE.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;

                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }

            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }

            return r;



        }




        /// <summary>
        ///  System.TimeoutException Details just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, System.TimeoutException exTO)
        {

            //   Marines#1

            int r = -1;

            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exTO);
                _StackTracePreFixx = p.ReturnString;
            }


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = Convert.ToString(exTO.TargetSite);
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = 0;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = Convert.ToString(_StackTracePreFixx + exTO.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exTO.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }

            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }

            return r;

        }

        /// <summary>
        ///  SQL Exception Details just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, SqlException sqlex)
        {


            int r = -1;


            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(sqlex);
                _StackTracePreFixx = p.ReturnString;
            }

            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = Convert.ToString(sqlex.Procedure);
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = Convert.ToString(sqlex.LineNumber);
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = 0;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(sqlex.Procedure);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(sqlex.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(sqlex.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }
            return r;

        }




        /// <summary>
        ///  ExceptionDetails just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, Exception exD)
        {
            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exD);
                _StackTracePreFixx = p.ReturnString;
            }

            int r = -1;
            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exD.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exD.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exD.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;

                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;

                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }
            return r;

        }







        /// <summary>
        ///  System.IO.DirectoryNotFoundException just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, System.IO.DirectoryNotFoundException exDNF)
        {

            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exDNF);
                _StackTracePreFixx = p.ReturnString;
            }

            int r = -1;
            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exDNF.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exDNF.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exDNF.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;


                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }

            }

            return r;

        }












        /// <summary>
        ///  System.IO.FileNotFoundException just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, System.IO.FileNotFoundException exFNF)
        {


            int r = -1;

            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exFNF);
                _StackTracePreFixx = p.ReturnString;
            }


            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exFNF.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exFNF.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = Convert.ToString(_PreFixx + exFNF.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;

                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }
            return r;
        }




        /// <summary>
        ///  System.IO.FileLoadException just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, System.IO.FileLoadException exFLE)
        {

            int r = -1;


            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exFLE);
                _StackTracePreFixx = p.ReturnString;
            }

            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exFLE.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exFLE.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exFLE.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;

                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }
            return r;

        }




        /// <summary>
        ///  System.IO.PathTooLongException just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, System.IO.PathTooLongException exPTL)
        {



            int r = -1;

            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exPTL);
                _StackTracePreFixx = p.ReturnString;
            }

            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exPTL.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exPTL.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exPTL.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }
            }
            return r;
        }





        /// <summary>
        ///  System.IO.DriveNotFoundException just pass the execption to it and it does all the rest
        ///  
        /// </summary>
        /// <remarks>Log</remarks>
        public int ExceptionDetails(string _ReferenceID, System.IO.DriveNotFoundException exDNF)
        {


            int r = -1;

            using (ParseStackTrace p = new ParseStackTrace())
            {
                p.Go(exDNF);
                _StackTracePreFixx = p.ReturnString;
            }

            try
            {

                // Create new SqlConnection object.
                //
                using (SqlConnection con = new SqlConnection(_ConnectionString))
                {
                    con.Open();
                    //
                    // Create new SqlCommand object.
                    //
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandText = _spLOGED;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@exception_reference_id", SqlDbType.VarChar).Value = _ReferenceID;
                        cmd.Parameters.Add("@exception_module", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_page", SqlDbType.VarChar).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_from_user_id", SqlDbType.Int).Value = DBNull.Value;
                        cmd.Parameters.Add("@exception_procedure", SqlDbType.VarChar).Value = Convert.ToString(exDNF.TargetSite);
                        cmd.Parameters.Add("@exception_original_msg", SqlDbType.VarChar).Value = _StackTracePreFixx + Convert.ToString(exDNF.Message);
                        cmd.Parameters.Add("@exception_stack_trace", SqlDbType.VarChar).Value = _PreFixx + Convert.ToString(exDNF.StackTrace);
                        cmd.Parameters.Add("@ed_id", SqlDbType.BigInt);

                        cmd.Parameters["@ed_id"].Direction = ParameterDirection.Output;


                        cmd.Parameters.AddWithValue("@status", SqlDbType.Int);
                        cmd.Parameters["@status"].Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        r = -Convert.ToInt32(cmd.Parameters["@ed_id"].Value);
                    }
                }

            }
            catch (Exception ex)
            {
                r = -1;
                if (_FailOver)
                {
                    using (LogToEventLog el = new LogToEventLog())
                    {
                        el.WriteEventError("Log to ED Failed", 1, (_PreFixx + ex.Message));

                    }
                }

            }
            finally
            {

            }


            return r;

        }


        /// <summary>
        /// Full Log
        /// </summary>
        /// <remarks>Full log - this fills out every thing</remarks>
        public int MLOG(string VendorName, string VendorError, string REQID, string stime, string rtime, string REQBH03, string RESBH03, string SP, string RP, string RES, string REQ)
        {

            string MLOG_SPL = "usp_insert_into_mlog";

            int r = -1;

            if (_MLOG)
            {
                try
                {


                    // Create new SqlConnection object.
                    //
                    using (SqlConnection con = new SqlConnection(_ConnectionString))
                    {
                        con.Open();
                        //
                        // Create new SqlCommand object.
                        //
                        using (SqlCommand cmd = new SqlCommand(MLOG_SPL, con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@VendorName", SqlDbType.VarChar, 50).Value = VendorName;
                            cmd.Parameters.Add("@VendorError", SqlDbType.VarChar, 255).Value = VendorError;
                            cmd.Parameters.Add("@REQID", SqlDbType.Int).Value = Convert.ToInt32(REQID);
                            cmd.Parameters.Add("@Stime", SqlDbType.VarChar, 50).Value = stime;
                            cmd.Parameters.Add("@Rtime", SqlDbType.VarChar, 50).Value = rtime;
                            cmd.Parameters.Add("@REQBH03 ", SqlDbType.VarChar, 50).Value = REQBH03;
                            cmd.Parameters.Add("@RESBH03 ", SqlDbType.VarChar, 50).Value = RESBH03;
                            cmd.Parameters.Add("@SP", SqlDbType.VarChar, 50).Value = SP; //Convert.ToString(exDNF.TargetSite);
                            cmd.Parameters.Add("@RP", SqlDbType.VarChar, 50).Value = RP;  //Convert.ToString(exDNF.Message);
                            cmd.Parameters.Add("@REQ", SqlDbType.VarChar).Value = _PreFixx + REQ; // Convert.ToString(exDNF.StackTrace);
                            cmd.Parameters.Add("@RES", SqlDbType.VarChar).Value = _PreFixx + RES; // Convert.ToString(exDNF.StackTrace);

                            cmd.Parameters.Add("@MLOG_ID", SqlDbType.Int, 1);
                            cmd.Parameters["@MLOG_ID"].Direction = ParameterDirection.Output;
                            cmd.ExecuteNonQuery();//
                            // Invoke ExecuteReader method.
                            // 
                            r = Convert.ToInt32(cmd.Parameters["@MLOG_ID"].Value.ToString());
                        }
                        con.Close();
                    }

                }
                catch (Exception ex)
                {
                    r = -1;
                    if (_FailOver)
                    {
                        using (LogToEventLog el = new LogToEventLog())
                        {
                            el.WriteEventError(_PreFixx + "Log to MLOG Failed", 1, (_PreFixx + ex.Message));

                        }
                    }

                }
            }
            return r;


        }

        public void LogInformation(string info)
        {






        }
        public static int LineNumber(Exception e)
        {

            int linenum = -1;

            try
            {

                linenum = Convert.ToInt32(e.StackTrace.Substring(e.StackTrace.LastIndexOf(":line") + 5));

            }

            catch
            {

                //Stack trace is not available!

            }

            return linenum;

        }




        public int LogToITS()
        {




            return 0;
        }




        private string Replace(string sExMsg, string p1, string p2)
        {

            return "";
            // throw new NotImplementedException();
        }
    }
}
