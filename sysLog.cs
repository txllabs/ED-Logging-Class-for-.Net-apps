//***********************************************************************************************************
// TXLLabs Business Rules - Logging Module
// syslog - System Logging Class
//***********************************************************************************************************
// Purpose: Provides system logging functionality for application and system events using syslog standard
// Database: Requires stored procedures for syslog insertion
// Compliance: HIPAA Security Rule - Audit Logging
//***********************************************************************************************************

using System;
using System.Data;
using System.Data.SqlClient;
using TXLLabs.BusinessRules.CoreLibraryII;

namespace TXLLabs.BusinessRules.Logging
{
    /// <summary>
    /// System logging class for application and system events
    /// </summary>
    public class syslog : IDisposable
    {
        //***********************************************************************************************************
        // CLASS LEVEL DECLARATIONS
        //***********************************************************************************************************
        private bool _disposed = false;
        private string _ConnectionString = string.Empty;
        private string spSyslogInsert = string.Empty;
        private logExecption _logException = new logExecption();

        // Properties for storing data
        private long _syslogId = 0;
        private DateTime _logTimestamp = DateTime.MinValue;
        private int _severityCode = 0;
        private int _facilityCode = 0;
        private string _hostName = string.Empty;
        private string _applicationName = string.Empty;
        private string _processId = string.Empty;
        private string _messageTagName = string.Empty;
        private string _structuredData = string.Empty;
        private string _message = string.Empty;
        private string _exceptionDetails = string.Empty;
        private string _prefixData = string.Empty;
        private int _isDeleted = 0;

        //***********************************************************************************************************
        // CONSTRUCTORS AND DESTRUCTOR
        //***********************************************************************************************************
        /// <summary>
        /// Default constructor - initializes class with default settings
        /// </summary>
        public syslog()
        {
            _disposed = false;
            _ConnectionString = string.Empty;
            spSyslogInsert = string.Empty;
            _syslogId = 0;
            _logTimestamp = DateTime.MinValue;
            _severityCode = 0;
            _facilityCode = 0;
            _hostName = string.Empty;
            _applicationName = string.Empty;
            _processId = string.Empty;
            _messageTagName = string.Empty;
            _structuredData = string.Empty;
            _message = string.Empty;
            _exceptionDetails = string.Empty;
            _prefixData = string.Empty;
            _isDeleted = 0;
        }

        /// <summary>
        /// Destructor - ensures proper cleanup
        /// </summary>
        ~syslog()
        {
            Dispose(false);
        }

        //***********************************************************************************************************
        // PROPERTIES
        //***********************************************************************************************************
        /// <summary>
        /// Gets or sets the connection string
        /// </summary>
        public string ConnectionString
        {

            set
            {
                _ConnectionString = value;
                _logException.ConnectionString = _ConnectionString;
            }
        }

        /// <summary>
        /// Gets or sets the syslog ID (returned after insert)
        /// </summary>
        public long SyslogId
        {
            get
            {
                return _syslogId;
            }
            set
            {
                _syslogId = value;
            }
        }

        /// <summary>
        /// Gets or sets the log timestamp
        /// </summary>
        public DateTime LogTimestamp
        {
            get
            {
                return _logTimestamp;
            }
            set
            {
                _logTimestamp = value;
            }
        }

        /// <summary>
        /// Gets or sets the severity code (0-7 per syslog standard)
        /// </summary>
        public int SeverityCode
        {
            get
            {
                return _severityCode;
            }
            set
            {
                _severityCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the facility code (0-23 per syslog standard)
        /// </summary>
        public int FacilityCode
        {
            get
            {
                return _facilityCode;
            }
            set
            {
                _facilityCode = value;
            }
        }

        /// <summary>
        /// Gets or sets the host name
        /// </summary>
        public string HostName
        {
            get
            {
                return _hostName;
            }
            set
            {
                _hostName = value;
            }
        }

        /// <summary>
        /// Gets or sets the application name
        /// </summary>
        public string ApplicationName
        {
            get
            {
                return _applicationName;
            }
            set
            {
                _applicationName = value;
            }
        }

        /// <summary>
        /// Gets or sets the process ID
        /// </summary>
        public string ProcessId
        {
            get
            {
                return _processId;
            }
            set
            {
                _processId = value;
            }
        }

        /// <summary>
        /// Gets or sets the message tag name
        /// </summary>
        public string MessageTagName
        {
            get
            {
                return _messageTagName;
            }
            set
            {
                _messageTagName = value;
            }
        }

        /// <summary>
        /// Gets or sets the structured data (JSON format)
        /// </summary>
        public string StructuredData
        {
            get
            {
                return _structuredData;
            }
            set
            {
                _structuredData = value;
            }
        }

        /// <summary>
        /// Gets or sets the log message
        /// </summary>
        public string Message
        {
            get
            {
                return _message;
            }
            set
            {
                _message = value;
            }
        }

        /// <summary>
        /// Gets or sets the exception details
        /// </summary>
        public string ExceptionDetails
        {
            get
            {
                return _exceptionDetails;
            }
            set
            {
                _exceptionDetails = value;
            }
        }

        /// <summary>
        /// Gets or sets the prefix data
        /// </summary>
        public string PrefixData
        {
            get
            {
                return _prefixData;
            }
            set
            {
                _prefixData = value;
            }
        }

        /// <summary>
        /// Gets or sets the is_deleted flag (0 = active, 1 = deleted, -1 = archived)
        /// </summary>
        public int IsDeleted
        {
            get
            {
                return _isDeleted;
            }
            set
            {
                _isDeleted = value;
            }
        }

        //***********************************************************************************************************
        // PUBLIC METHODS
        //***********************************************************************************************************
        /// <summary>
        /// Populates the class with connection string and stored procedure names from singleton
        /// </summary>
        /// <returns>0 = success, negative = error code from logException</returns>
        //public int PopulateClass()
        //{
        //    int r = -1;

        //    try
        //    {
        //        // Instantiate singleton instance
        //        Config singletonInstance = Config.Instance;

        //        // Populate connection string (for backward compatibility)
        //        _ConnectionString = singletonInstance.ConnectionString;
        //        _logException.ConnectionString = _ConnectionString;

        //        // Populate stored procedure names from config table in tenant's database
        //        spSyslogInsert = singletonInstance.GetStoredProcedureName("SyslogInsert");

        //        r = 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        int errorCode = 0;
        //        errorCode = _logException.ExceptionDetails(ex.Message, ex.StackTrace);
        //        r = -errorCode;
        //    }

        //    return r;
        //}

        /// <summary>
        /// Inserts a syslog entry
        /// </summary>
        /// <returns>0 = success, positive = syslog ID, negative = error code from logException</returns>
        public int Insert()
        {
            int r = -1;

            try
            {
                // Validate required fields
                if (_logTimestamp == DateTime.MinValue)
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("LogTimestamp is required", "");
                    r = -errorCode;
                    return r;
                }

                // Validate severity code (0-7)
                switch (_severityCode)
                {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                        // Valid severity code
                        break;
                    default:
                        int errorCode = 0;
                        errorCode = _logException.ExceptionDetails("Invalid severity code: " + Convert.ToString(_severityCode) + ". Must be 0-7.", "");
                        r = -errorCode;
                        return r;
                }

                // Validate facility code (0-23)
                switch (_facilityCode)
                {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 10:
                    case 11:
                    case 12:
                    case 13:
                    case 14:
                    case 15:
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                    case 21:
                    case 22:
                    case 23:
                        // Valid facility code
                        break;
                    default:
                        int errorCode = 0;
                        errorCode = _logException.ExceptionDetails("Invalid facility code: " + Convert.ToString(_facilityCode) + ". Must be 0-23.", "");
                        r = -errorCode;
                        return r;
                }

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_syslog_insert", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add("@log_timestamp", SqlDbType.DateTime).Value = _logTimestamp;
                        command.Parameters.Add("@severity_code", SqlDbType.Int).Value = _severityCode;
                        command.Parameters.Add("@facility_code", SqlDbType.Int).Value = _facilityCode;
                        command.Parameters.Add("@host_name", SqlDbType.VarChar, 256).Value = _hostName;
                        command.Parameters.Add("@application_name", SqlDbType.VarChar, 256).Value = _applicationName;
                        command.Parameters.Add("@process_id", SqlDbType.VarChar, 64).Value = _processId;
                        command.Parameters.Add("@message_tag_name", SqlDbType.VarChar, 128).Value = _messageTagName;
                        command.Parameters.Add("@structured_data", SqlDbType.VarChar, 1024).Value = _structuredData;
                        command.Parameters.Add("@message", SqlDbType.Text).Value = _message;
                        command.Parameters.Add("@exception_details", SqlDbType.Text).Value = _exceptionDetails;
                        command.Parameters.Add("@prefix_data", SqlDbType.Text).Value = _prefixData;
      
                        SqlParameter syslogIdParam = new SqlParameter("@syslog_id", SqlDbType.BigInt);
                        syslogIdParam.Direction = ParameterDirection.Output;
                        command.Parameters.Add(syslogIdParam);

         

                        command.ExecuteNonQuery();

                        _syslogId = Convert.ToInt64(syslogIdParam.Value);
                        r = Convert.ToInt32(_syslogId);
                    }
                }
            }
            catch (Exception ex)
            {
                int errorCode = 0;
                errorCode = _logException.ExceptionDetails(ex.Message, ex.StackTrace);
                r = -errorCode;
            }

            return r;
        }

        /// <summary>
        /// Clears all properties to default values
        /// </summary>
        /// <returns>0 = success, negative = error code from logException</returns>
        public int Clear()
        {
            int r = -1;

            try
            {
                _syslogId = 0;
                _logTimestamp = DateTime.MinValue;
                _severityCode = 0;
                _facilityCode = 0;
                _hostName = string.Empty;
                _applicationName = string.Empty;
                _processId = string.Empty;
                _messageTagName = string.Empty;
                _structuredData = string.Empty;
                _message = string.Empty;
                _exceptionDetails = string.Empty;
                _prefixData = string.Empty;
                _isDeleted = 0;

                r = 0;
            }
            catch (Exception ex)
            {
                int errorCode = 0;
                errorCode = _logException.ExceptionDetails(ex.Message, ex.StackTrace);
                r = -errorCode;
            }

            return r;
        }

        //***********************************************************************************************************
        // PRIVATE METHODS
        //***********************************************************************************************************

        //***********************************************************************************************************
        // DISPOSE METHODS
        //***********************************************************************************************************
        /// <summary>
        /// Disposes of resources used by this instance
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Protected dispose method for cleanup
        /// </summary>
        /// <param name="disposing">True if disposing managed resources</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                // Dispose managed resources
                if (_logException != null)
                {
                    _logException.Dispose();
                    _logException = null;
                }
            }

            _disposed = true;
        }
    }
}

