using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.CustomHelper
{
    public class MessageHelper
    {
        public static string ExceptionMessage
        {
            get
            {
                return "Something went wrong. Please try after some time.";
            }
        }
        public static string ExceptionsendMessage
        {
            get
            {
                return "error in sending mail.";
            }
        }
        #region role management
        public static string RoleAdded
        {
            get
            {
                return "Role Added Successfully.";
            }
        }
        public static string RoleUpdated
        {
            get
            {
                return "Role Updated Successfully.";
            }
        }
        public static string RoleStatusUpdated
        {
            get
            {
                return "Role Status Updated Successfully.";
            }
        }
        #endregion

        #region user management

        public static string UserRegister
        {
            get
            {
                return "User Register Successfully.";
            }
        }
        public static string UserAdded
        {
            get
            {
                return "User Added Successfully.";
            }
        }
        public static string UserUpdated
        {
            get
            {
                return "User Updated Successfully.";
            }
        }
        public static string UserStatusUpdated
        {
            get
            {
                return "User Status Updated Successfully.";
            }
        }

        public static string UserEmailExists
        {
            get
            {
                return "Email ID Already Registered.";
            }
        }

        public static string InvalidCredentials
        {
            get
            {
                return "Invalid Email & Password.";
            }
        }

        public static string EmailNotRegistered
        {
            get
            {
                return "Email ID Not Registered";
            }
        }
        public static string ResetLinkSent
        {
            get
            {
                return "Reset password link has been sent to your email id";
            }
        }
        #endregion

        #region common setting
        public static string CompanyDetailsUpdate
        {
            get
            {
                return "Company Details Updated Successfully.";
            }
        }

        public static string PasswordUpdated
        {
            get
            {
                return "Password Updated Successfully.";
            }
        }

        public static string CurrentPasswordNotValid
        {
            get
            {
                return "Current Password is Not Valid.";
            }
        }

        public static string mailActionworkFlow
        {
            get
            {
                return "Work Flow Added Successfully.";
            }
        }
        public static string MailActionUpdate
        {
            get
            {
                return "Approval Flow Update Successfully.";
            }
        }

        public static string MailActionDelete
        {
            get
            {
                return "Work Flow Deleted Successfully.";
            }
        }
        #endregion


        #region vendor management
        public static string VendorAdded
        {
            get
            {
                return "Vendor Added Successfully.";
            }
        }
        public static string VendorUpdated
        {
            get
            {
                return "Vendor Updated Successfully.";
            }
        }

        #endregion

        #region Email Configuration
        public static string EmailConfigurationAdded
        {
            get
            {
                return "Email Configuration Added Successfully.";
            }
        }
        public static string EmailConfigurationUpdated
        {
            get
            {
                return "Email Configuration Updated Successfully.";
            }
        }

        public static string EmailConfigurationStatusUpdated
        {
            get
            {
                return "Email Configuration Status Updated Successfully.";
            }
        }

        public static string EmailConfigurationExists
        {
            get
            {
                return "Email Configuration for user already exists.";
            }
        }

        public static string EmailConfigurationTestFail
        {
            get
            {
                return "Email Test failed. Please verify your configuartion.";
            }
        }

        #endregion

        #region client
        public static string ClientAdded
        {
            get
            {
                return "Contact Added Successfully.";
            }
        }
        public static string ClientUpdated
        {
            get
            {
                return "Client Updated Successfully.";
            }
        }

        public static string ClientFormAdded
        {
            get
            {
                return "Client Form Added Successfully.";
            }
        }

        public static string ClientFormUpdated
        {
            get
            {
                return "Client Form Updated Successfully.";
            }
        }

        #endregion

        #region client poc
        public static string ClientPOCAdded
        {
            get
            {
                return "Client POC Added Successfully.";
            }
        }
        public static string ClientPOCUpdated
        {
            get
            {
                return "Client POC Updated Successfully.";
            }
        }

        public static string ClientPocFormAdded
        {
            get
            {
                return "Client POC Form Added Successfully.";
            }
        }

        public static string ClientPocFormUpdated
        {
            get
            {
                return "Client POC Form Updated Successfully.";
            }
        }

        #endregion

        #region candidates
        public static string CandidateAdded
        {
            get
            {
                return "Candidate Added Successfully.";
            }
        }
        public static string CandidateUpdated
        {
            get
            {
                return "Candidate Updated Successfully.";
            }
        }

        #endregion

        #region job opening
        public static string JobOpeningAdded
        {
            get
            {
                return "Job Opening Added Successfully.";
            }
        }
        public static string JobOpeningUpdated
        {
            get
            {
                return "Job Opening Updated Successfully.";
            }
        }

        #endregion

        #region interview
        public static string InterviewAdded
        {
            get
            {
                return "Interview Added Successfully.";
            }
        }
        public static string InterviewUpdated
        {
            get
            {
                return "Interview Updated Successfully.";
            }
        }
        public static string InterviewFeedbackUpdated
        {
            get
            {
                return "Interview Feedback Updated Successfully.";
            }
        }

        public static string InterviewAlreadyExists
        {
            get
            {
                return "Interview Already Exists.";
            }
        }

        #endregion

        #region attachment
        public static string AttachmentAdded
        {
            get
            {
                return "Attachment Added Successfully.";
            }
        }

        public static string AttachmentDeleted
        {
            get
            {
                return "Attachment Deleted Successfully.";
            }
        }

        #endregion

        #region notes
        public static string NoteAdded
        {
            get
            {
                return "Note Added Successfully.";
            }
        }

        public static string NoteUpdated
        {
            get
            {
                return "Note Updated Successfully.";
            }
        }

        public static string NoteDeleted
        {
            get
            {
                return "Note Deleted Successfully.";
            }
        }

        #endregion

        #region email
        public static string EmailSent
        {
            get
            {
                return "Email Sent Successfully.";
            }
        }

        public static string EmailConfiguartionNotFound
        {
            get
            {
                return "Email Configuartion Not Found.";
            }
        }

        #endregion

        #region template module
        public static string TemplateAdded
        {
            get
            {
                return "Template Added Successfully.";
            }
        }
        public static string TemplateUdated
        {
            get
            {
                return "Template Updated Successfully.";
            }
        }

        #endregion

        #region Skill
        public static string SkillAdded
        {
            get
            {
                return "Skill Added Successfully.";
            }
        }
        public static string SkillUpdated
        {
            get
            {
                return "Skill Updated Successfully.";
            }
        }

        #endregion



        #region lead data list
        public static string LeadDataAdded
        {
            get
            {
                return "Lead Added Successfully.";
            }
        }

        public static string LeadDataUpdated
        {
            get
            {
                return "Lead Updated Successfully.";
            }
        }

        public static string LeadFormAdded
        {
            get
            {
                return "Lead Form Added Successfully.";
            }
        }

        public static string LeadFormUpdated
        {
            get
            {
                return "Lead Form Updated Successfully.";
            }
        }

        public static string LeadActionUpdated
        {
            get
            {
                return "Lead Action Updated Successfully.";
            }
        }

        public static string LeadStageUpdated
        {
            get
            {
                return "Lead Stage Updated Successfully.";
            }
        }

        public static string LeadMailStatusUpdated
        {
            get
            {
                return "Lead Mail Status Updated Successfully.";
            }
        }

        #endregion

        #region partner data list 

        public static string PartnerDataAdded
        {
            get
            {
                return "Partner Added Successfully.";
            }
        }

        public static string PartnerDataUpdated
        {
            get
            {
                return "Partner Updated Successfully.";
            }
        }

        public static string PartnerFormAdded
        {
            get
            {
                return "Partner Form Added Successfully.";
            }
        }

        public static string PartnerFormUpdated
        {
            get
            {
                return "Partner Form Updated Successfully.";
            }
        }

        public static string PartnerActionUpdated
        {
            get
            {
                return "Partner Action Updated Successfully.";
            }
        }

        public static string PartnerStageUpdated
        {
            get
            {
                return "Partner Stage Updated Successfully.";
            }
        }

        public static string PartnerMailStatusUpdated
        {
            get
            {
                return "Partner Mail Status Updated Successfully.";
            }
        }


        #endregion


        #region deal data list
        public static string DealDataAdded
        {
            get
            {
                return "Ticket Added Successfully.";
            }
        }

        public static string DealDataUpdated
        {
            get
            {
                return "Ticket Updated Successfully.";
            }
        }
        public static string Ticketapprove
        {
            get
            {
                return "Ticket Successfully Approved.";
            }
        }

        public static string DealFormAdded
        {
            get
            {
                return "Ticket Form Added Successfully.";
            }
        }

        public static string DealFormUpdated
        {
            get
            {
                return "Ticket Form Updated Successfully.";
            }
        }

        public static string DealActionUpdated
        {
            get
            {
                return "Ticket Action Updated Successfully.";
            }
        }

        public static string DealPaymentDataUpdated
        {
            get
            {
                return "Deal Payment Data Updated Successfully.";
            }
        }

        #endregion

        #region dropdown master
        public static string DropdownAdded
        {
            get
            {
                return "Dropdown Added Successfully.";
            }
        }

        public static string DropdownUpdated
        {
            get
            {
                return "Dropdown Updated Successfully.";
            }
        }
        public static string DropdownStatusUpdated
        {
            get
            {
                return "Dropdown Status Updated Successfully.";
            }
        }
        public static string DropdownDeleted
        {
            get
            {
                return "Dropdown Deleted Successfully.";
            }
        }

        public static string DropdownDeletedError
        {
            get
            {
                return "Dropdown value used by some other entry. Please delete that entry to conitune.";
            }
        }
        #endregion
        public static string ContactSave
        {
            get
            {
                return "Contact Added Successfully.";
            }
        }
    }
}