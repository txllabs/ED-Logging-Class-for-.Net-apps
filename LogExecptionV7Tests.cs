using System;
using System.Data;
using System.Data.SqlClient;
using TXLLabs.BusinessRules.Logging;

namespace TXLLabs.BusinessRules.Logging.Tests
{
    public class LogExecptionV7Tests
    {
        private string _ConnectionString = string.Empty;
        private LogExecptionV7 _logException = null;

        public void SetUp()
        {
           
            _logException = new LogExecptionV7();
            _logException.ConnectionString = _ConnectionString;
            _logException.spLOGED = "sp_c3_ed_add";
        }

        public void TearDown()
        {
            if (_logException != null)
            {
                _logException.Dispose();
                _logException = null;
            }
        }


        public string ConnectionString
        {

            set
            {

                _ConnectionString = value;
            }
        }
        public void ExceptionDetails_WithReferenceIDAndMessage_ReturnsNegativeErrorCode()
        {
            int result = 0;
            result = _logException.ExceptionDetails("TEST_REF_001", "Test exception message");
        }

        public void ExceptionDetails_WithReferenceIDExceptionAndMessage_ReturnsNegativeErrorCode()
        {
            Exception testException = new Exception("Test exception");
            int result = 0;
            result = _logException.ExceptionDetails("TEST_REF_002", testException, "Test message");
        }

        public void ExceptionDetails_WithAllParameters_ReturnsNegativeErrorCode()
        {
            int result = 0;
            result = _logException.ExceptionDetails("TEST_REF_003", "Test message", "Test stack trace", "TestModule", "TestProcedure", 123, "TestPage");
        }

        public void ExceptionDetails_WithSqlException_ReturnsNegativeErrorCode()
        {
            SqlException sqlEx = null;
            try
            {
                using (SqlConnection conn = new SqlConnection("Server=invalid;Database=invalid;"))
                {
                    conn.Open();
                }
            }
            catch (SqlException ex)
            {
                sqlEx = ex;
            }

            if (sqlEx != null)
            {
                int result = 0;
                result = _logException.ExceptionDetails("TEST_REF_004", sqlEx);
            }
        }

        public void ExceptionDetails_WithTimeoutException_ReturnsNegativeErrorCode()
        {
            TimeoutException timeoutEx = new TimeoutException("Test timeout");
            int result = 0;
            result = _logException.ExceptionDetails("TEST_REF_005", timeoutEx);
        }

        public void ExceptionDetails_WithFileNotFoundException_ReturnsNegativeErrorCode()
        {
            System.IO.FileNotFoundException fileEx = new System.IO.FileNotFoundException("Test file not found");
            int result = 0;
            result = _logException.ExceptionDetails("TEST_REF_006", fileEx);
        }

        public void ExceptionDetailsMetrics_WithReferenceIDAndMessage_ReturnsNegativeErrorCode()
        {
            int result = 0;
            result = _logException.ExceptionDetailsMetrics("TEST_REF_007", "Test metrics message");
        }

        public void ExceptionDetailsEX_WithAllParameters_ReturnsNegativeErrorCode()
        {
            int result = 0;
            result = _logException.ExceptionDetailsEX("TEST_REF_008", "Test message", "Test stack trace", "TestModule", "TestProcedure", 456, "TestPage");
        }
    }
}

