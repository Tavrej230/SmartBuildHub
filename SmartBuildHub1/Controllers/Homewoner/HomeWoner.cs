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

namespace SmartBuildHub1.Controllers.Homewoner
{
    public class HomeWonerController : Controller
    {
        [HttpGet]
        public ActionResult AddProject()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddProject(FormCollection form, string[] AddRooms, string[] Outdoor)
        {
            if (Session["UserId"] == null) return RedirectToAction("ViewProject", "HomeWoner");

            try
            {
                int homeOwnerId = Convert.ToInt32(Session["HomeOwnerId"]);
                string projectName = form["ProjectName"];

                decimal budget;
                decimal.TryParse(form["Budget"], out budget);

                int duration;
                int.TryParse(form["Duration"], out duration);

                string location = form["Location"];
                string plotSize = form["PlotSize"];
                string houseType = form["HouseType"];

                int floors;
                int.TryParse(form["Floors"], out floors);

                string basement = form["Basement"];
                string parking = form["Parking"];

                int bedrooms;
                int.TryParse(form["Bedrooms"], out bedrooms);

                int bathrooms;
                int.TryParse(form["Bathrooms"], out bathrooms);

                string kitchenOnEachFloor = form["KitchenOnEachFloor"];
                string additionalRooms = AddRooms != null ? string.Join(", ", AddRooms) : "";
                string outdoorAreas = Outdoor != null ? string.Join(", ", Outdoor) : "";

                string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AddProject", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@HomeOwnerId", homeOwnerId);
                        cmd.Parameters.AddWithValue("@ProjectName", string.IsNullOrEmpty(projectName) ? (object)DBNull.Value : projectName);
                        cmd.Parameters.AddWithValue("@DurationDays", duration);
                        cmd.Parameters.AddWithValue("@Budget", budget);
                        cmd.Parameters.AddWithValue("@Location", string.IsNullOrEmpty(location) ? (object)DBNull.Value : location);
                        cmd.Parameters.AddWithValue("@PlotSize", string.IsNullOrEmpty(plotSize) ? (object)DBNull.Value : plotSize);
                        cmd.Parameters.AddWithValue("@HouseType", string.IsNullOrEmpty(houseType) ? (object)DBNull.Value : houseType);
                        cmd.Parameters.AddWithValue("@NoOfFloor", floors);
                        cmd.Parameters.AddWithValue("@Basement", string.IsNullOrEmpty(basement) ? (object)DBNull.Value : basement);
                        cmd.Parameters.AddWithValue("@Parking", string.IsNullOrEmpty(parking) ? (object)DBNull.Value : parking);
                        cmd.Parameters.AddWithValue("@Bedrooms", bedrooms);
                        cmd.Parameters.AddWithValue("@Bathrooms", bathrooms);
                        cmd.Parameters.AddWithValue("@KitchenOnEachFloor", string.IsNullOrEmpty(kitchenOnEachFloor) ? (object)DBNull.Value : kitchenOnEachFloor);
                        cmd.Parameters.AddWithValue("@AdditionalRooms", string.IsNullOrEmpty(additionalRooms) ? (object)DBNull.Value : additionalRooms);
                        cmd.Parameters.AddWithValue("@OutdoorAreas", string.IsNullOrEmpty(outdoorAreas) ? (object)DBNull.Value : outdoorAreas);
                        cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }

                return RedirectToAction("ViewProject");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View();
            }
        }

        public ActionResult HomeWonerDashboard()
        {
            int homeOwnerId = Convert.ToInt32(Session["HomeOwnerId"]);
            var model = new HomeOwnerDshboardModel { RecentProjects = new List<RecentProject>() };
            string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            using (SqlConnection con = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("Sp_GetHomeOwnerDashboardCounts", con);
                cmd.Parameters.AddWithValue("@HomeOwnerId", homeOwnerId);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
{
    model.TotalProjects = rdr["TotalProjects"] != DBNull.Value
        ? Convert.ToInt32(rdr["TotalProjects"])
        : 0;

    model.RunningProjects = rdr["RunningProjects"] != DBNull.Value
        ? Convert.ToInt32(rdr["RunningProjects"])
        : 0;

    model.CompletedProjects = rdr["CompletedProjects"] != DBNull.Value
        ? Convert.ToInt32(rdr["CompletedProjects"])
        : 0;
}

ViewBag.TotalProjects = model.TotalProjects;
ViewBag.RunningProjects = model.RunningProjects;
ViewBag.CompletedProjects = model.CompletedProjects;

                    rdr.NextResult();
                    while (rdr.Read())
                    {
                        model.RecentProjects.Add(new RecentProject
                        {
                            ProjectName = rdr["ProjectName"].ToString(),
                            Status = rdr["Status"].ToString(),
                            ProgressPercent = Convert.ToInt32(rdr["ProgressPercent"])
                        });
                    }
                }
            }
            ViewBag.ProjectCount = model.RecentProjects.Count;
            ViewBag.HomeOwnerId = homeOwnerId;
            return View(model);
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
        public ActionResult EditProfile(string FullName, string ContactNo, string Email, string Address, string Bio, HttpPostedFileBase ProfilePicFile)
        {
            try
            {
                if (Session["UserId"] == null || Session["UserType"] == null)
                {
                    TempData["msg"] = "Session expired. Please login again.";
                    return RedirectToAction("Login");
                }

                string profilePicPath = null; 
                if (ProfilePicFile != null && ProfilePicFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(ProfilePicFile.FileName);
                    fileName = Session["UserId"].ToString() + "_" + fileName;

                    string folderPath = Server.MapPath("~/Images/");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string fullPath = Path.Combine(folderPath, fileName);
                    ProfilePicFile.SaveAs(fullPath);

                    profilePicPath = "~/Images/" + fileName; 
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
        public ActionResult ViewProject()
        {
            int currentOwnerId = Convert.ToInt32(Session["HomeOwnerId"]);
            List<ViewProject> lst = new List<ViewProject>();
            string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetProjects", con))
                    {
                        cmd.Parameters.AddWithValue("@HomeOwnerId", currentOwnerId);
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                ViewProject p = new ViewProject();

                                p.HomeOwnerId = Convert.ToInt32(dr["HomeOwnerId"]);
                                p.ProjectName = dr["ProjectName"] != DBNull.Value ? dr["ProjectName"].ToString() : "-";
                                p.DurationDays = dr["DurationDays"] != DBNull.Value ? Convert.ToInt32(dr["DurationDays"]) : 0;
                                p.Budget = dr["Budget"] != DBNull.Value ? Convert.ToDecimal(dr["Budget"]) : 0;
                                p.Location = dr["Location"] != DBNull.Value ? dr["Location"].ToString() : "-";
                                p.PlotSize = dr["PlotSize"] != DBNull.Value ? dr["PlotSize"].ToString() : "-";
                                p.HouseType = dr["HouseType"] != DBNull.Value ? dr["HouseType"].ToString() : "-";

                                p.NoOfFloor = dr["NoOfFloor"] != DBNull.Value ? Convert.ToInt32(dr["NoOfFloor"]) : 0;
                                p.Basement = dr["Basement"] != DBNull.Value ? dr["Basement"].ToString() : "-";
                                p.Parking = dr["Parking"] != DBNull.Value ? dr["Parking"].ToString() : "-";
                                p.Bedrooms = dr["Bedrooms"] != DBNull.Value ? Convert.ToInt32(dr["Bedrooms"]) : 0;
                                p.Bathrooms = dr["Bathrooms"] != DBNull.Value ? Convert.ToInt32(dr["Bathrooms"]) : 0;
                                p.KitchenOnEachFloor = dr["KitchenOnEachFloor"] != DBNull.Value ? dr["KitchenOnEachFloor"].ToString() : "-";
                                p.AdditionalRooms = dr["AdditionalRooms"] != DBNull.Value ? dr["AdditionalRooms"].ToString() : "";
                                p.OutdoorAreas = dr["OutdoorAreas"] != DBNull.Value ? dr["OutdoorAreas"].ToString() : "";
                                p.CreatedDate = dr["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(dr["CreatedDate"]) : DateTime.Now;

                                lst.Add(p);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                ViewBag.Error = "Data load karne me dikkat: " + ex.Message;
            }

            return View(lst);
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
        public ActionResult CompleteProject()
        {
            // 1. Session Security Check
            if (Session["HomeOwnerId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int homeOwnerId = Convert.ToInt32(Session["HomeOwnerId"]);
            DataTable dt = new DataTable();

            string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
            using (SqlConnection con = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand("Sp_GetCompletedProjects", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HomeOwnerId", homeOwnerId);

                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // 3. Data View ko bhejna
            return View(dt);
        }
        public ActionResult RunningProject()
        {
            if (Session["HomeOwnerId"] == null)
            {
                return RedirectToAction("Login", "Account"); // अगर लॉग इन नहीं है तो लॉगिन पर भेजें
            }

            int currentOwnerId = Convert.ToInt32(Session["HomeOwnerId"]);
            DataTable dt = new DataTable();
            string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetRunningProjects", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@HomeOwnerId", currentOwnerId);

                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // एरर को ViewBag में रखें ताकि View पर दिख सके
                ViewBag.Error = "Data load karne me dikkat: " + ex.Message;
            }

            return View(dt);
        }
        public ActionResult ViewUpdates(int? id) // यहाँ int? का प्रयोग करें
        {
            // अगर id नहीं है, तो डैशबोर्ड या किसी अन्य पेज पर वापस भेजें
            if (id == null)
            {
                return RedirectToAction("Dashboard", "HomeWoner");
            }

            DataTable dt = new DataTable();
            string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = @"SELECT ph.*, p.Status AS ProjectStatus 
                         FROM ProgressHistory ph
                         JOIN Projects p ON ph.ProjectId = p.ProjectId
                         WHERE ph.ProjectId = @ProjectId 
                         ORDER BY ph.UpdateDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // यहाँ id का उपयोग सुरक्षित रूप से करें
                    cmd.Parameters.AddWithValue("@ProjectId", id.Value);
                    con.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return View(dt);
        }
        private string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
        public ActionResult ViewContructorApplication(int? id) 
        {
            if (id == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var model = GetProjectApplications(id.Value);
            System.Diagnostics.Debug.WriteLine("Total Applications found: " + model.Count);
            return View(model);
        }

        private List<ApplicationViewModel> GetProjectApplications(int projectId)
        {
            List<ApplicationViewModel> list = new List<ApplicationViewModel>();

            try
            {
                using (SqlConnection con = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_GetProjectApplications", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProjectId", projectId);

                        con.Open();
                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                list.Add(new ApplicationViewModel
                                {
                                    SNo = Convert.ToInt32(rdr["SNo"]),
                                    ContractorName = rdr["ContractorName"].ToString(),
                                    DesignPath = rdr["DesignPath"].ToString(),
                                    EstimatedBudget = Convert.ToDecimal(rdr["EstimatedBudget"]),
                                    EstimatedDuration = rdr["EstimatedDuration"].ToString(),
                                    Status = rdr["Status"].ToString(),
                                    SubmittedAt = Convert.ToDateTime(rdr["SubmittedAt"]).ToString(),
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                Console.WriteLine(ex.Message);
            }
            return list;
        }
        [HttpPost]
        public ActionResult AcceptApplication(int id, int? projectId)
        {
            try
            {
                // connString local variable ki tarah use karein ya class level field
                string connectionString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_AcceptApplication", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ApplicationId", id);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                TempData["Error"] = "Failed to accept application.";
            }
            if (projectId.HasValue)
            {
                return RedirectToAction("ViewContructorApplication", new { id = projectId.Value });
            }
            else
            {
                return Redirect(Request.UrlReferrer.ToString());
            }
        }
        [HttpPost]
        public ActionResult RejectApplication(int id, int? projectId)
        {
            try
            {
                string connString = @"Data Source=DESKTOP-C8RER82;Initial Catalog=SmartBuildHub;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("Sp_RejectApplication", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ApplicationId", id);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
            }

            return RedirectToAction("ViewContructorApplication", new { id = projectId });
        }
        public ActionResult LogOut()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Home");
        }
    }



}
