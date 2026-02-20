//***********************************************************************************************************
// TXLLabs Business Rules - Logging Module
// Changelog - Database Schema Change Tracking Class
//***********************************************************************************************************
// Purpose: Provides functionality to track database schema changes, DDL modifications, and deployment history
// Database: Requires stored procedures for changelog operations
// Compliance: Database Change Management and Audit Trail
//***********************************************************************************************************

using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TXLLabs.BusinessRules.CoreLibraryII;

namespace TXLLabs.BusinessRules.Logging
{
    /// <summary>
    /// Changelog class for tracking database schema changes and deployment history
    /// </summary>
    public class Changelog : IDisposable
    {
        //***********************************************************************************************************
        // CLASS LEVEL DECLARATIONS
        //***********************************************************************************************************
        private bool _disposed = false;
        private string _ConnectionString = string.Empty;
        private logExecption _logException = new logExecption();

        // Properties for storing data
        private long _changelogId = 0;
        private string _version = string.Empty;
        private DateTime _changeDate = DateTime.MinValue;
        private string _changeType = string.Empty;
        private string _objectType = string.Empty;
        private string _objectName = string.Empty;
        private string _schemaName = "dbo";
        private string _description = string.Empty;
        private string _ddlFile = string.Empty;
        private string _appliedBy = string.Empty;
        private DateTime _appliedDate = DateTime.MinValue;
        private string _rollbackScript = string.Empty;

        //***********************************************************************************************************
        // CONSTRUCTORS AND DESTRUCTOR
        //***********************************************************************************************************
        /// <summary>
        /// Default constructor - initializes class with default settings
        /// </summary>
        public Changelog()
        {
            _disposed = false;
            _ConnectionString = string.Empty;
            _changelogId = 0;
            _version = string.Empty;
            _changeDate = DateTime.MinValue;
            _changeType = string.Empty;
            _objectType = string.Empty;
            _objectName = string.Empty;
            _schemaName = "dbo";
            _description = string.Empty;
            _ddlFile = string.Empty;
            _appliedBy = string.Empty;
            _appliedDate = DateTime.MinValue;
            _rollbackScript = string.Empty;
        }

        /// <summary>
        /// Destructor - ensures proper cleanup
        /// </summary>
        ~Changelog()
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
        /// Gets or sets the changelog ID (returned after insert)
        /// </summary>
        public long ChangelogId
        {
            get
            {
                return _changelogId;
            }
            set
            {
                _changelogId = value;
            }
        }

        /// <summary>
        /// Gets or sets the version
        /// </summary>
        public string Version
        {
            get
            {
                return _version;
            }
            set
            {
                _version = value;
            }
        }

        /// <summary>
        /// Gets or sets the change date
        /// </summary>
        public DateTime ChangeDate
        {
            get
            {
                return _changeDate;
            }
            set
            {
                _changeDate = value;
            }
        }

        /// <summary>
        /// Gets or sets the change type (CREATE, ALTER, DROP, etc.)
        /// </summary>
        public string ChangeType
        {
            get
            {
                return _changeType;
            }
            set
            {
                _changeType = value;
            }
        }

        /// <summary>
        /// Gets or sets the object type (TABLE, PROCEDURE, FUNCTION, etc.)
        /// </summary>
        public string ObjectType
        {
            get
            {
                return _objectType;
            }
            set
            {
                _objectType = value;
            }
        }

        /// <summary>
        /// Gets or sets the object name
        /// </summary>
        public string ObjectName
        {
            get
            {
                return _objectName;
            }
            set
            {
                _objectName = value;
            }
        }

        /// <summary>
        /// Gets or sets the schema name (default: dbo)
        /// </summary>
        public string SchemaName
        {
            get
            {
                return _schemaName;
            }
            set
            {
                _schemaName = value;
            }
        }

        /// <summary>
        /// Gets or sets the description
        /// </summary>
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                _description = value;
            }
        }

        /// <summary>
        /// Gets or sets the DDL file path
        /// </summary>
        public string DdlFile
        {
            get
            {
                return _ddlFile;
            }
            set
            {
                _ddlFile = value;
            }
        }

        /// <summary>
        /// Gets or sets who applied the change
        /// </summary>
        public string AppliedBy
        {
            get
            {
                return _appliedBy;
            }
            set
            {
                _appliedBy = value;
            }
        }

        /// <summary>
        /// Gets or sets when the change was applied
        /// </summary>
        public DateTime AppliedDate
        {
            get
            {
                return _appliedDate;
            }
            set
            {
                _appliedDate = value;
            }
        }

        /// <summary>
        /// Gets or sets the rollback script path
        /// </summary>
        public string RollbackScript
        {
            get
            {
                return _rollbackScript;
            }
            set
            {
                _rollbackScript = value;
            }
        }

        //***********************************************************************************************************
        // PUBLIC METHODS
        //***********************************************************************************************************
        /// <summary>
        /// Adds a new changelog entry
        /// </summary>
        /// <returns>0 = success, positive = changelog ID, negative = error code from logException</returns>
        public int Add()
        {
            int r = -1;

            try
            {
                // Validate required fields
                if (string.IsNullOrEmpty(_version))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("Version is required", "");
                    r = -errorCode;
                    return r;
                }

                if (string.IsNullOrEmpty(_changeType))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("ChangeType is required", "");
                    r = -errorCode;
                    return r;
                }

                if (string.IsNullOrEmpty(_objectType))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("ObjectType is required", "");
                    r = -errorCode;
                    return r;
                }

                if (string.IsNullOrEmpty(_objectName))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("ObjectName is required", "");
                    r = -errorCode;
                    return r;
                }

                if (string.IsNullOrEmpty(_appliedBy))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("AppliedBy is required", "");
                    r = -errorCode;
                    return r;
                }

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_changelog_add", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.Add("@version", SqlDbType.VarChar, 50).Value = _version;
                        command.Parameters.Add("@change_type", SqlDbType.VarChar, 50).Value = _changeType;
                        command.Parameters.Add("@object_type", SqlDbType.VarChar, 50).Value = _objectType;
                        command.Parameters.Add("@object_name", SqlDbType.VarChar, 255).Value = _objectName;
                        command.Parameters.Add("@schema_name", SqlDbType.VarChar, 50).Value = _schemaName;
                        command.Parameters.Add("@description", SqlDbType.VarChar).Value = _description;
                        command.Parameters.Add("@ddl_file", SqlDbType.VarChar, 500).Value = _ddlFile;
                        command.Parameters.Add("@applied_by", SqlDbType.VarChar, 255).Value = _appliedBy;
                        command.Parameters.Add("@rollback_script", SqlDbType.VarChar, 500).Value = _rollbackScript;

                        SqlParameter changelogIdParam = new SqlParameter("@changelog_id", SqlDbType.BigInt);
                        changelogIdParam.Direction = ParameterDirection.Output;
                        command.Parameters.Add(changelogIdParam);

                        command.ExecuteNonQuery();

                        _changelogId = Convert.ToInt64(changelogIdParam.Value);
                        r = Convert.ToInt32(_changelogId);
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
        /// Gets changelog entries by version
        /// </summary>
        /// <param name="version">Version to search for</param>
        /// <returns>List of changelog entries, or null on error</returns>
        public List<Changelog> GetByVersion(string version)
        {
            List<Changelog> results = null;

            try
            {
                if (string.IsNullOrEmpty(version))
                {
                    _logException.ExceptionDetails("Version is required", "");
                    return null;
                }

                results = new List<Changelog>();

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_changelog_get_by_version", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@version", SqlDbType.VarChar, 50).Value = version;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Changelog entry = new Changelog();
                                entry._changelogId = Convert.ToInt64(reader["changelog_id"]);
                                entry._version = reader["version"].ToString();
                                entry._changeDate = Convert.ToDateTime(reader["change_date"]);
                                entry._changeType = reader["change_type"].ToString();
                                entry._objectType = reader["object_type"].ToString();
                                entry._objectName = reader["object_name"].ToString();
                                entry._schemaName = reader["schema_name"].ToString();
                                entry._description = reader["description"].ToString();
                                entry._ddlFile = reader["ddl_file"].ToString();
                                entry._appliedBy = reader["applied_by"].ToString();
                                entry._appliedDate = Convert.ToDateTime(reader["applied_date"]);
                                entry._rollbackScript = reader["rollback_script"].ToString();
                                entry._ConnectionString = _ConnectionString;

                                results.Add(entry);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logException.ExceptionDetails(ex.Message, ex.StackTrace);
                results = null;
            }

            return results;
        }

        /// <summary>
        /// Gets changelog entries by object
        /// </summary>
        /// <param name="objectType">Object type (TABLE, PROCEDURE, etc.)</param>
        /// <param name="objectName">Object name</param>
        /// <param name="schemaName">Schema name (default: dbo)</param>
        /// <returns>List of changelog entries, or null on error</returns>
        public List<Changelog> GetByObject(string objectType, string objectName, string schemaName = "dbo")
        {
            List<Changelog> results = null;

            try
            {
                if (string.IsNullOrEmpty(objectType))
                {
                    _logException.ExceptionDetails("ObjectType is required", "");
                    return null;
                }

                if (string.IsNullOrEmpty(objectName))
                {
                    _logException.ExceptionDetails("ObjectName is required", "");
                    return null;
                }

                results = new List<Changelog>();

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_changelog_get_by_object", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@object_type", SqlDbType.VarChar, 50).Value = objectType;
                        command.Parameters.Add("@object_name", SqlDbType.VarChar, 255).Value = objectName;
                        command.Parameters.Add("@schema_name", SqlDbType.VarChar, 50).Value = schemaName;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Changelog entry = new Changelog();
                                entry._changelogId = Convert.ToInt64(reader["changelog_id"]);
                                entry._version = reader["version"].ToString();
                                entry._changeDate = Convert.ToDateTime(reader["change_date"]);
                                entry._changeType = reader["change_type"].ToString();
                                entry._objectType = reader["object_type"].ToString();
                                entry._objectName = reader["object_name"].ToString();
                                entry._schemaName = reader["schema_name"].ToString();
                                entry._description = reader["description"].ToString();
                                entry._ddlFile = reader["ddl_file"].ToString();
                                entry._appliedBy = reader["applied_by"].ToString();
                                entry._appliedDate = Convert.ToDateTime(reader["applied_date"]);
                                entry._rollbackScript = reader["rollback_script"].ToString();
                                entry._ConnectionString = _ConnectionString;

                                results.Add(entry);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logException.ExceptionDetails(ex.Message, ex.StackTrace);
                results = null;
            }

            return results;
        }

        /// <summary>
        /// Gets the most recent changelog entries
        /// </summary>
        /// <param name="count">Number of entries to retrieve (default: 50)</param>
        /// <returns>List of changelog entries, or null on error</returns>
        public List<Changelog> GetRecent(int count = 50)
        {
            List<Changelog> results = null;

            try
            {
                results = new List<Changelog>();

                using (SqlConnection connection = new SqlConnection(_ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("sp_changelog_get_recent", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@count", SqlDbType.Int).Value = count;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Changelog entry = new Changelog();
                                entry._changelogId = Convert.ToInt64(reader["changelog_id"]);
                                entry._version = reader["version"].ToString();
                                entry._changeDate = Convert.ToDateTime(reader["change_date"]);
                                entry._changeType = reader["change_type"].ToString();
                                entry._objectType = reader["object_type"].ToString();
                                entry._objectName = reader["object_name"].ToString();
                                entry._schemaName = reader["schema_name"].ToString();
                                entry._description = reader["description"].ToString();
                                entry._ddlFile = reader["ddl_file"].ToString();
                                entry._appliedBy = reader["applied_by"].ToString();
                                entry._appliedDate = Convert.ToDateTime(reader["applied_date"]);
                                entry._rollbackScript = reader["rollback_script"].ToString();
                                entry._ConnectionString = _ConnectionString;

                                results.Add(entry);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logException.ExceptionDetails(ex.Message, ex.StackTrace);
                results = null;
            }

            return results;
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
                _changelogId = 0;
                _version = string.Empty;
                _changeDate = DateTime.MinValue;
                _changeType = string.Empty;
                _objectType = string.Empty;
                _objectName = string.Empty;
                _schemaName = "dbo";
                _description = string.Empty;
                _ddlFile = string.Empty;
                _appliedBy = string.Empty;
                _appliedDate = DateTime.MinValue;
                _rollbackScript = string.Empty;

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

        /// <summary>
        /// Scans a directory for DDL files and populates the changelog table
        /// </summary>
        /// <param name="ddlDirectory">Root directory containing DDL files</param>
        /// <param name="appliedBy">User/applicant name for the changelog entries</param>
        /// <param name="version">Version to use if not found in filename (e.g., "2026r1")</param>
        /// <returns>Number of changelog entries created, or negative error code</returns>
        public int ImportDdlFiles(string ddlDirectory, string appliedBy, string version = "2026r1")
        {
            int r = -1;
            int successCount = 0;

            try
            {
                if (string.IsNullOrEmpty(ddlDirectory))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("DDL directory path is required", "");
                    r = -errorCode;
                    return r;
                }

                if (!Directory.Exists(ddlDirectory))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("DDL directory does not exist: " + ddlDirectory, "");
                    r = -errorCode;
                    return r;
                }

                if (string.IsNullOrEmpty(appliedBy))
                {
                    int errorCode = 0;
                    errorCode = _logException.ExceptionDetails("AppliedBy is required", "");
                    r = -errorCode;
                    return r;
                }

                // Get all DDL files recursively
                string[] ddlFiles = Directory.GetFiles(ddlDirectory, "*.ddl", SearchOption.AllDirectories);

                foreach (string ddlFile in ddlFiles)
                {
                    try
                    {
                        // Extract version from filename if possible (e.g., "c3_phone_2026r1.ddl" -> "2026r1")
                        string fileVersion = ExtractVersionFromFilename(ddlFile);
                        if (string.IsNullOrEmpty(fileVersion))
                        {
                            fileVersion = version;
                        }

                        // Read and parse the DDL file
                        string ddlContent = File.ReadAllText(ddlFile);
                        List<DdlObjectInfo> objects = ParseDdlFile(ddlContent, ddlFile);

                        // Create changelog entries for each object found
                        foreach (DdlObjectInfo objInfo in objects)
                        {
                            _version = fileVersion;
                            _changeType = objInfo.ChangeType;
                            _objectType = objInfo.ObjectType;
                            _objectName = objInfo.ObjectName;
                            _schemaName = objInfo.SchemaName;
                            _description = objInfo.Description;
                            _ddlFile = ddlFile;
                            _appliedBy = appliedBy;
                            _appliedDate = DateTime.Now;

                            int addResult = Add();
                            if (addResult > 0)
                            {
                                successCount++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logException.ExceptionDetails("Error processing DDL file: " + ddlFile + " - " + ex.Message, ex.StackTrace);
                    }
                }

                r = successCount;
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
        /// Extracts version from filename (e.g., "c3_phone_2026r1.ddl" -> "2026r1")
        /// </summary>
        private string ExtractVersionFromFilename(string filePath)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            // Look for pattern like "2026r1", "2026r2", etc.
            Match match = Regex.Match(fileName, @"(\d{4}r\d+)");
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// Parses a DDL file to extract object information
        /// </summary>
        private List<DdlObjectInfo> ParseDdlFile(string ddlContent, string filePath)
        {
            List<DdlObjectInfo> objects = new List<DdlObjectInfo>();

            // Normalize line endings and remove comments
            string normalizedContent = Regex.Replace(ddlContent, @"\/\*[\s\S]*?\*\/", "", RegexOptions.Multiline);
            normalizedContent = Regex.Replace(normalizedContent, @"--.*", "");

            // Pattern to match CREATE TABLE
            MatchCollection tableMatches = Regex.Matches(normalizedContent, 
                @"CREATE\s+TABLE\s+(?:\[?dbo\]?\.)?\[?(\w+)\]?", 
                RegexOptions.IgnoreCase | RegexOptions.Multiline);
            
            foreach (Match match in tableMatches)
            {
                objects.Add(new DdlObjectInfo
                {
                    ChangeType = "CREATE",
                    ObjectType = "TABLE",
                    ObjectName = match.Groups[1].Value,
                    SchemaName = "dbo",
                    Description = "Table created from DDL file"
                });
            }

            // Pattern to match CREATE PROCEDURE
            MatchCollection procMatches = Regex.Matches(normalizedContent,
                @"CREATE\s+PROCEDURE\s+(?:\[?dbo\]?\.)?\[?(\w+)\]?",
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            foreach (Match match in procMatches)
            {
                objects.Add(new DdlObjectInfo
                {
                    ChangeType = "CREATE",
                    ObjectType = "PROCEDURE",
                    ObjectName = match.Groups[1].Value,
                    SchemaName = "dbo",
                    Description = "Stored procedure created from DDL file"
                });
            }

            // Pattern to match ALTER TABLE
            MatchCollection alterTableMatches = Regex.Matches(normalizedContent,
                @"ALTER\s+TABLE\s+(?:\[?dbo\]?\.)?\[?(\w+)\]?",
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            foreach (Match match in alterTableMatches)
            {
                objects.Add(new DdlObjectInfo
                {
                    ChangeType = "ALTER",
                    ObjectType = "TABLE",
                    ObjectName = match.Groups[1].Value,
                    SchemaName = "dbo",
                    Description = "Table altered from DDL file"
                });
            }

            // Pattern to match ALTER PROCEDURE
            MatchCollection alterProcMatches = Regex.Matches(normalizedContent,
                @"ALTER\s+PROCEDURE\s+(?:\[?dbo\]?\.)?\[?(\w+)\]?",
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            foreach (Match match in alterProcMatches)
            {
                objects.Add(new DdlObjectInfo
                {
                    ChangeType = "ALTER",
                    ObjectType = "PROCEDURE",
                    ObjectName = match.Groups[1].Value,
                    SchemaName = "dbo",
                    Description = "Stored procedure altered from DDL file"
                });
            }

            // Pattern to match DROP TABLE
            MatchCollection dropTableMatches = Regex.Matches(normalizedContent,
                @"DROP\s+TABLE\s+(?:\[?dbo\]?\.)?\[?(\w+)\]?",
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            foreach (Match match in dropTableMatches)
            {
                objects.Add(new DdlObjectInfo
                {
                    ChangeType = "DROP",
                    ObjectType = "TABLE",
                    ObjectName = match.Groups[1].Value,
                    SchemaName = "dbo",
                    Description = "Table dropped from DDL file"
                });
            }

            // Pattern to match DROP PROCEDURE
            MatchCollection dropProcMatches = Regex.Matches(normalizedContent,
                @"DROP\s+PROCEDURE\s+(?:\[?dbo\]?\.)?\[?(\w+)\]?",
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            foreach (Match match in dropProcMatches)
            {
                objects.Add(new DdlObjectInfo
                {
                    ChangeType = "DROP",
                    ObjectType = "PROCEDURE",
                    ObjectName = match.Groups[1].Value,
                    SchemaName = "dbo",
                    Description = "Stored procedure dropped from DDL file"
                });
            }

            // If no objects found, create a generic entry for the file
            if (objects.Count == 0)
            {
                string fileName = Path.GetFileName(filePath);
                objects.Add(new DdlObjectInfo
                {
                    ChangeType = "CREATE",
                    ObjectType = "FILE",
                    ObjectName = fileName,
                    SchemaName = "dbo",
                    Description = "DDL file processed"
                });
            }

            return objects;
        }

        //***********************************************************************************************************
        // PRIVATE METHODS
        //***********************************************************************************************************

        /// <summary>
        /// Helper class to store DDL object information
        /// </summary>
        private class DdlObjectInfo
        {
            public string ChangeType { get; set; }
            public string ObjectType { get; set; }
            public string ObjectName { get; set; }
            public string SchemaName { get; set; }
            public string Description { get; set; }
        }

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
