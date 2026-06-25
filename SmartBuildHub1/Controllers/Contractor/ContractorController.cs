using SmartBuildHub1.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SmartBuildHub1.Controllers.Contractor
{
    public class ContractorController : Controller
    {
        // GET: Contractor
        public ActionResult ContractorDashboard()
        {
            // 1. Safe check: Agar session expire ho gaya ho toh user login page par chala jaye
            if (Session["ContractorId"] == null)
            {
                return RedirectToAction("Login", "Home");
            }
            int contractorId = Convert.ToInt32(Session["ContractorId"]);
            string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // 1. STORED PROCEDURE CALL (Teeno cards ka count lane ke liye)
                using (SqlCommand cmd = new SqlCommand("Sp_GetContractorDashboardCounts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ContractorId", contractorId);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // SQL ke select column names se matching data utha rahe hain
                            ViewBag.AvailableProjectsCount = Convert.ToInt32(reader["AvailableCount"]);
                            ViewBag.AppliedProjectsCount = Convert.ToInt32(reader["AppliedCount"]);
                            ViewBag.AssignedProjectsCount = Convert.ToInt32(reader["AssignedCount"]);
                        }
                    }
                } // reader aur cmd yahan close ho jayenge

                // 2. TABLE QUERY (Niche recent applications table me data dikhane ke liye)
                string tableQuery = @"
    SELECT ISNULL(p.ProjectName, 'Project Applied') AS ProjectName, 
           pa.EstimatedBudget AS Budget, 
           pa.Status 
    FROM ProjectApplications pa
    LEFT JOIN Projects p ON pa.ProjectId = p.ProjectId -- Yahan FIX kiya hai
    WHERE pa.ContractorId = @ContractorId
    ORDER BY pa.Id DESC";

                List<RecentApplicationModel> recentAppsList = new List<RecentApplicationModel>();
                using (SqlCommand cmdTable = new SqlCommand(tableQuery, conn))
                {
                    cmdTable.CommandType = CommandType.Text;
                    cmdTable.Parameters.AddWithValue("@ContractorId", contractorId);
                    using (SqlDataReader readerTable = cmdTable.ExecuteReader())
                    {
                        while (readerTable.Read())
                        {
                            recentAppsList.Add(new RecentApplicationModel
                            {
                                ProjectName = readerTable["ProjectName"].ToString(),
                                Budget = Convert.ToDecimal(readerTable["Budget"]),
                                Status = readerTable["Status"].ToString()
                            });
                        }
                    }
                }
                // View me data bhejne ke liye
                ViewBag.RecentApplications = recentAppsList;
            }

            return View();
        }
        [HttpGet]
        public ActionResult EditProfile()
        {
            if (Session["UserId"] == null || Session["UserType"] == null)
            {
                return RedirectToAction("Login");
            }

            try
            {
                string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_ViewProfile", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(Session["UserId"]));
                        cmd.Parameters.AddWithValue("@UserType", Session["UserType"].ToString());

                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                ViewBag.FullName = dr["FullName"].ToString();
                                ViewBag.ContactNo = dr["ContactNo"].ToString();
                                ViewBag.Email = dr["Email"].ToString();
                                ViewBag.UserType = dr["UserType"].ToString();
                                ViewBag.Address = dr["Address"] != DBNull.Value ? dr["Address"].ToString() : "";
                                ViewBag.Bio = dr["Bio"] != DBNull.Value ? dr["Bio"].ToString() : "";
                                ViewBag.ProfilePic = dr["ProfilePic"] != DBNull.Value ? dr["ProfilePic"].ToString() : "~/Images/default-user.png";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Error loading profile: " + ex.Message;
            }

            return View();
        }
        [HttpPost]
        public ActionResult EditProfile(string FullName, string ContactNo, string Email, string Address, string Bio, HttpPostedFileBase ProfilePic) // <-- Yahan ProfilePic kiya gaya hai
        {
            try
            {
                if (Session["UserId"] == null || Session["UserType"] == null)
                {
                    TempData["msg"] = "Session expired. Please login again.";
                    return RedirectToAction("Login");
                }

                string profilePicPath = null;
                if (ProfilePic != null && ProfilePic.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(ProfilePic.FileName);
                    fileName = Session["UserId"].ToString() + "_" + fileName;

                    string folderPath = Server.MapPath("~/Images/");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string fullPath = Path.Combine(folderPath, fileName);
                    ProfilePic.SaveAs(fullPath);

                    profilePicPath = "~/Images/" + fileName;
                    Session["ProfilePic"] = profilePicPath;
                }
                else
                {
                   
                    profilePicPath = Session["ProfilePic"] != null ? Session["ProfilePic"].ToString() : null;
                }

                string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_EditProfile", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(Session["UserId"]));
                        cmd.Parameters.AddWithValue("@FullName", FullName);
                        cmd.Parameters.AddWithValue("@ContactNo", ContactNo);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Address", (object)Address ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Bio", (object)Bio ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ProfilePic", (object)profilePicPath ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@UserType", Session["UserType"].ToString());

                        con.Open();
                        int a = cmd.ExecuteNonQuery();

                        if (a > 0)
                        {
                            Session["FullName"] = FullName;
                            TempData["msg"] = "Profile Updated Successfully";
                            return RedirectToAction("ViewProfile");
                        }
                        else
                        {
                            TempData["msg"] = "Profile Not Updated";
                            return RedirectToAction("EditProfile");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Error: " + ex.Message;
            }

            return RedirectToAction("EditProfile");
        }
        [HttpGet]
        public ActionResult ViewProfile()
        {
            try
            {
                if (Session["UserId"] == null || Session["UserType"] == null)
                {
                    TempData["msg"] = "Session expired. Please login again.";
                    return RedirectToAction("Login");
                }

                string fullName = "User Name";
                string contactNo = "ContactNo";
                string email = "Email";
                string address = "";
                string bio = "";
                string profilePic = "~/Images/default-user.png";

                string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_ViewProfile", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(Session["UserId"]));
                        cmd.Parameters.AddWithValue("@UserType", Session["UserType"].ToString());

                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                fullName = dr["FullName"].ToString();
                                contactNo = dr["ContactNo"].ToString();
                                email = dr["Email"].ToString();
                                address = dr["Address"] != DBNull.Value ? dr["Address"].ToString() : "";
                                bio = dr["Bio"] != DBNull.Value ? dr["Bio"].ToString() : "";
                                profilePic = dr["ProfilePic"] != DBNull.Value ? dr["ProfilePic"].ToString() : "~/Images/default-user.png";
                            }
                        }
                    }
                }
                ViewBag.FullName = fullName;
                ViewBag.ContactNo = contactNo;
                ViewBag.Email = email;
                ViewBag.Address = address;
                ViewBag.Bio = bio;
                ViewBag.ProfilePic = profilePic;
                ViewBag.UserType = Session["UserType"].ToString();
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Error: " + ex.Message;
            }

            return View();
        }

        public ActionResult NewProject()
        {
           
            List<NewProjectModel> projectList = new List<NewProjectModel>();
            string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetProjects", conn))
                {
                 
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        int serialNo = 1;
                        while (rdr.Read())
                        {
                            NewProjectModel project = new NewProjectModel
                            {
                                SNo = serialNo++,
                                Id = Convert.ToInt32(rdr["ProjectId"]),
                                ProjectName = rdr["ProjectName"].ToString(),
                                DurationDays = Convert.ToInt32(rdr["DurationDays"]),
                                Budget = Convert.ToDecimal(rdr["Budget"]),
                                Location = rdr["Location"].ToString(),
                                Status = rdr["Status"].ToString(),
                                PlotSize = rdr["PlotSize"].ToString(),
                                HouseType = rdr["HouseType"].ToString(),
                                NoOfFloor = rdr["NoOfFloor"].ToString(),
                                Basement = rdr["Basement"].ToString(),
                                Parking = rdr["Parking"].ToString(),
                                Bedrooms = rdr["Bedrooms"].ToString(),
                                Bathrooms = Convert.ToInt32(rdr["Bathrooms"]),
                                KitchenOnEachFloor = rdr["KitchenOnEachFloor"].ToString(),
                                AdditionalRooms = rdr["AdditionalRooms"].ToString(),
                                OutdoorAreas = rdr["OutdoorAreas"].ToString(),
                                HomeownerName = rdr["FullName"].ToString(),
                                HomeownerPhone = rdr["ContactNo"].ToString(),
                                HomeownerImage = rdr["ProfilePic"] != DBNull.Value ? rdr["ProfilePic"].ToString() : "/Images/default.png",

                            };
                            projectList.Add(project);
                        }
                    }
                }
            }

            return View(projectList);
        }

        // 1. GET METHOD: Form load hote waqt ID capture karne ke liye
        [HttpGet]
        public ActionResult ApplyProject(int? id, int? projectId)
        {
            if (Session["ContractorId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Dono parameters me se jo bhi mil jaye
            int? finalId = id ?? projectId;

            // Agar binding fail ho gayi ho, toh direct URL QueryString se nikalenge
            if (finalId == null)
            {
                string queryId = Request.QueryString["id"] ?? Request.QueryString["projectId"];
                if (!string.IsNullOrEmpty(queryId))
                {
                    finalId = Convert.ToInt32(queryId);
                }
            }

            ViewBag.ProjectId = finalId;
            return View();
        }


        // 2. POST METHOD: Form submit hone par data save karne ke liye
        [HttpPost]
        public ActionResult ApplyProject(int? id, int? projectId, string Description, HttpPostedFileBase DesignFile, decimal EstimatedBudget = 0, string EstimatedDuration = "")
        {
            if (Session["ContractorId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Step A: Pehle check karein kya parameter me ID aayi?
            int? finalProjectId = id ?? projectId;

            // Step B: Agar parameter me nahi aayi, toh Form ke data se khinch kar nikalenge
            if (finalProjectId == null)
            {
                string formId = Request.Form["projectId"] ?? Request.Form["id"];
                string queryId = Request.QueryString["projectId"] ?? Request.QueryString["id"];
                string combinedId = formId ?? queryId;

                if (!string.IsNullOrEmpty(combinedId))
                {
                    finalProjectId = Convert.ToInt32(combinedId);
                }
            }

            // Agar sab kuch karne ke baad bhi ID nahi mili
            if (finalProjectId == null)
            {
                TempData["msg"] = "Project ID is missing. Form data could not be read.";
                return RedirectToAction("ContractorDashboard");
            }

            int pId = finalProjectId.Value;
            int contractorId = Convert.ToInt32(Session["ContractorId"]);

            try
            {
                // ---- FILE UPLOAD LOGIC ----
                string designPath = null;
                if (DesignFile != null && DesignFile.ContentLength > 0)
                {
                    string fileName = "Design_" + pId + "_" + contractorId + "_" + Path.GetFileName(DesignFile.FileName);
                    string folderPath = Server.MapPath("~/Uploads/Designs/");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string fullPath = Path.Combine(folderPath, fileName);
                    DesignFile.SaveAs(fullPath);
                    designPath = "~/Uploads/Designs/" + fileName;
                }

                
                string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_ApplyProject", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectId", pId);
                        cmd.Parameters.AddWithValue("@ContractorId", contractorId);
                        cmd.Parameters.AddWithValue("@Description", (object)Description ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DesignPath", (object)designPath ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@EstimatedBudget", EstimatedBudget);
                        cmd.Parameters.AddWithValue("@EstimatedDuration", EstimatedDuration);

                        con.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0 || result == -1)
                        {
                            TempData["msg"] = "Proposal Submitted Successfully!";
                            return RedirectToAction("ContractorDashboard");
                        }
                        else
                        {
                            TempData["msg"] = "Failed to submit proposal in database.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Error: " + ex.Message;
            }

            ViewBag.ProjectId = pId;
            return View();
        }
        public ActionResult ProjectApplication()
        {
            // FIX 1: Session check
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int contractorId = Convert.ToInt32(Session["UserId"]);
            string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            List<SmartBuildHub1.Models.ContractorApllicationModel> appList = new List<SmartBuildHub1.Models.ContractorApllicationModel>();

            // FIX 2: 'AS FullName' ko badal kar 'AS HomeownerName' kiya taaki niche reader se match kare
            string query = @"SELECT 
    p.ProjectName, 
    h.FullName AS HomeownerName, 
    pa.DesignPath, 
    pa.EstimatedBudget, 
    pa.EstimatedDuration, 
    pa.Status, 
    pa.AppliedDate AS SubmittedAt
FROM [SmartBuildHub].[dbo].[ProjectApplications] pa
LEFT JOIN [SmartBuildHub].[dbo].[Projects] p ON pa.ProjectId = p.ProjectId
LEFT JOIN [SmartBuildHub].[dbo].[HomeOwners] h ON p.HomeOwnerId = h.Id  
WHERE pa.ContractorId = @ContractorId
ORDER BY pa.ProjectId DESC;";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@ContractorId", contractorId);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                appList.Add(new SmartBuildHub1.Models.ContractorApllicationModel
                                {
                                    ProjectName = reader["ProjectName"].ToString(),
                                    HomeownerName = reader["HomeownerName"].ToString(), // Ab ye crash nahi hoga
                                    DesignPath = reader["DesignPath"] != DBNull.Value ? reader["DesignPath"].ToString() : null,
                                    EstimatedBudget = Convert.ToDecimal(reader["EstimatedBudget"]),
                                    EstimatedDuration = reader["EstimatedDuration"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    SubmittedAt = reader["SubmittedAt"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["SubmittedAt"]) : null
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Database Error: " + ex.Message;
            }

            // FIX 3: ViewBag ka naam 'ProjectApplication' kiya jo aapke View se match karega
            ViewBag.ProjectApplication = appList;

            return View();
        }
        string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
        public ActionResult AssignedProjects()
        {
            int contractorId = Convert.ToInt32(Session["ContractorId"]);
            List<AssignedProjectViewModel> assignedList = new List<AssignedProjectViewModel>();

            using (SqlConnection con = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("Sp_GetContractorAssignedProjects", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ContractorId", contractorId);
                    con.Open();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            assignedList.Add(new AssignedProjectViewModel
                            {
                                Id = (rdr["ApplicationId"] != DBNull.Value) ? Convert.ToInt32(rdr["ApplicationId"]) : 0,
                                ProjectName = rdr["ProjectName"]?.ToString() ?? "",
                                FullName = rdr["HomeOwnerName"]?.ToString() ?? "",

                                // Ab ye '0' ko int mein convert kar dega, koi error nahi aayega!
                                Status = (rdr["Status"] != DBNull.Value) ? Convert.ToInt32(rdr["Status"]) : 0,

                                ProgressPercent = (rdr["ProgressPercent"] != DBNull.Value) ? Convert.ToInt32(rdr["ProgressPercent"]) : 0,
                                StartDate = (rdr["StartDate"] != DBNull.Value) ? Convert.ToDateTime(rdr["StartDate"]) : DateTime.Now
                            });
                        }
                    }
                }
            }
            return View(assignedList);
        }
        public ActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (Session["UserId"] == null || Session["UserType"] == null)
            {

                return RedirectToAction("Login", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            string userType = Session["UserType"].ToString().Trim();
            string tableName = "";
            if (userType == "Home Owner" || userType == "HomeOwner")
            {
                tableName = "HomeOwners";
            }
            else if (userType == "Contractor")
            {
                tableName = "Contractors";
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid user type.";
                return View(model);
            }

            string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string checkQuery = $"SELECT Password FROM {tableName} WHERE Id = @UserId";
                string currentPasswordInDb = "";

                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        currentPasswordInDb = result.ToString();
                    }
                }
                if (currentPasswordInDb != model.OldPassword)
                {
                    TempData["ErrorMessage"] = "Old password is incorrect.";
                    return View(model);
                }
                string updateQuery = $"UPDATE {tableName} SET Password = @NewPassword WHERE Id = @UserId";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@NewPassword", model.NewPassword);
                    updateCmd.Parameters.AddWithValue("@UserId", userId);

                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        TempData["SuccessMessage"] = "Password updated successfully!";
                        return RedirectToAction("ChangePassword");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Something went wrong. Please try again.";
                    }
                }
            }

            return View(model);
        }
        [HttpGet]
        public ActionResult AddProgress(int? projectId) // int? ka matlab nullable int
        {
            if (projectId == null)
            {
                return RedirectToAction("AssignedProjects");
            }

            ViewBag.ProjectId = projectId;
            return View();
        }
        [HttpPost]
        public ActionResult AddProgress(int ProjectId, string UpdateText, int ProgressPercent, HttpPostedFileBase file)
        {
            string filePath = null;
            if (file != null && file.ContentLength > 0)
            {
                string fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                filePath = "/Uploads/" + fileName;
                file.SaveAs(Server.MapPath(filePath));
            }

            string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_AddProjectUpdate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectId", ProjectId);
                    cmd.Parameters.AddWithValue("@UpdateText", UpdateText);
                    cmd.Parameters.AddWithValue("@ProgressPercent", ProgressPercent);
                    cmd.Parameters.AddWithValue("@ProgressImagePath", (object)filePath ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            
            return RedirectToAction("AssignedProjects");
        }
        public ActionResult LogOut()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Home");
        }
    }
}