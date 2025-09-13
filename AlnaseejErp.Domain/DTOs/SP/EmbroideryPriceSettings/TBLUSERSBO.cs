using System;
using System.Collections;
using System.Runtime.Serialization;

namespace MgateCMS.BusinessObjects.Admin
{
    [DataContract()]
    public class TBLUSERSBO
    {
        public TBLUSERSBO()
        {

        }

        public TBLUSERSBO(TBLUSERSBO ObjTBLUSERSBO)
        {
            this.USERID = ObjTBLUSERSBO.USERID;
            this.USERNAME = ObjTBLUSERSBO.USERNAME;
            this.PASSWORD = ObjTBLUSERSBO.PASSWORD;
            this.STATUSID = ObjTBLUSERSBO.STATUSID;
            this.GROUPID = ObjTBLUSERSBO.GROUPID;
            this.LASTLOGINTIME = ObjTBLUSERSBO.LASTLOGINTIME;
            this.KADIID = ObjTBLUSERSBO.KADIID;
            this.UIG_ID = ObjTBLUSERSBO.UIG_ID;
            this.USERPREPAID = ObjTBLUSERSBO.USERPREPAID;
            this.USERDISCOUNT = ObjTBLUSERSBO.USERDISCOUNT;
            this.DiscountValue = ObjTBLUSERSBO.DiscountValue;
            this.CommissionPercent = ObjTBLUSERSBO.CommissionPercent;
            this.EmployeeID = ObjTBLUSERSBO.EmployeeID;
            this.BranchID = ObjTBLUSERSBO.BranchID;
            this.Play = ObjTBLUSERSBO.Play;
            this.NotPlay = ObjTBLUSERSBO.NotPlay;
            this.FullName = ObjTBLUSERSBO.FullName;
            this.Lang = ObjTBLUSERSBO.Lang;
            this.IsDeleted = ObjTBLUSERSBO.IsDeleted;
            this.NotIsDeleted = ObjTBLUSERSBO.NotIsDeleted;
        }

        /// <summary>
        /// Summary description for TBLUSERSBO
        /// </summary>
        #region Private Variables
        private Int32 _USERID;
        private String _USERNAME;
        private String _PASSWORD;
        private Int32 _STATUSID;
        private Int32 _GROUPID;
        private DateTime _LASTLOGINTIME;
        private Int32 _KADIID;
        private Int32 _UIG_ID;
        private Double _USERPREPAID;
        private Double _USERDISCOUNT;
        private Double _DiscountValue;
        private Double _CommissionPercent;
        private Int32 _EmployeeID;
        private Int32 _BranchID;
        private Boolean _Play;
        private Boolean _NotPlay;
        private String _FullName;
        private Int32 _Lang;
        private Boolean _IsDeleted;
        private Boolean _NotIsDeleted;
        #endregion

        #region Public Search Variables
        public Boolean SearchUSERID = false;
        public Boolean SearchUSERNAME = false;
        public Boolean SearchPASSWORD = false;
        public Boolean SearchSTATUSID = false;
        public Boolean SearchGROUPID = false;
        public Boolean SearchLASTLOGINTIME = false;
        public Boolean SearchKADIID = false;
        public Boolean SearchUIG_ID = false;
        public Boolean SearchUSERPREPAID = false;
        public Boolean SearchUSERDISCOUNT = false;
        public Boolean SearchDiscountValue = false;
        public Boolean SearchCommissionPercent = false;
        public Boolean SearchEmployeeID = false;
        public Boolean SearchBranchID = false;
        public Boolean SearchPlay = false;
        public Boolean SearchNotPlay = false;
        public Boolean SearchFullName = false;
        public Boolean SearchLang = false;
        public Boolean SearchIsDeleted = false;
        public Boolean SearchNotIsDeleted = false;
        public Int32 SearchTopX = 0;
        #endregion

        #region Public Properties
        [DataMember(Name = "USERID")]
        public Int32 USERID
        {
            get
            {
                return _USERID;
            }
            set
            {
                _USERID = value;
            }
        }
        [DataMember(Name = "USERNAME")]
        public String USERNAME
        {
            get
            {
                return _USERNAME;
            }
            set
            {
                _USERNAME = value;
            }
        }
        [DataMember(Name = "PASSWORD")]
        public String PASSWORD
        {
            get
            {
                return _PASSWORD;
            }
            set
            {
                _PASSWORD = value;
            }
        }
        [DataMember(Name = "STATUSID")]
        public Int32 STATUSID
        {
            get
            {
                return _STATUSID;
            }
            set
            {
                _STATUSID = value;
            }
        }
        [DataMember(Name = "GROUPID")]
        public Int32 GROUPID
        {
            get
            {
                return _GROUPID;
            }
            set
            {
                _GROUPID = value;
            }
        }
        [DataMember(Name = "LASTLOGINTIME")]
        public DateTime LASTLOGINTIME
        {
            get
            {
                return _LASTLOGINTIME;
            }
            set
            {
                _LASTLOGINTIME = value;
            }
        }
        [DataMember(Name = "KADIID")]
        public Int32 KADIID
        {
            get
            {
                return _KADIID;
            }
            set
            {
                _KADIID = value;
            }
        }
        [DataMember(Name = "UIG_ID")]
        public Int32 UIG_ID
        {
            get
            {
                return _UIG_ID;
            }
            set
            {
                _UIG_ID = value;
            }
        }
        [DataMember(Name = "USERPREPAID")]
        public Double USERPREPAID
        {
            get
            {
                return _USERPREPAID;
            }
            set
            {
                _USERPREPAID = value;
            }
        }
        [DataMember(Name = "USERDISCOUNT")]
        public Double USERDISCOUNT
        {
            get
            {
                return _USERDISCOUNT;
            }
            set
            {
                _USERDISCOUNT = value;
            }
        }
        [DataMember(Name = "DiscountValue")]
        public Double DiscountValue
        {
            get
            {
                return _DiscountValue;
            }
            set
            {
                _DiscountValue = value;
            }
        }
        [DataMember(Name = "CommissionPercent")]
        public Double CommissionPercent
        {
            get
            {
                return _CommissionPercent;
            }
            set
            {
                _CommissionPercent = value;
            }
        }
        [DataMember(Name = "EmployeeID")]
        public Int32 EmployeeID
        {
            get
            {
                return _EmployeeID;
            }
            set
            {
                _EmployeeID = value;
            }
        }
        [DataMember(Name = "BranchID")]
        public Int32 BranchID
        {
            get
            {
                return _BranchID;
            }
            set
            {
                _BranchID = value;
            }
        }
        [DataMember(Name = "Play")]
        public Boolean Play
        {
            get
            {
                return _Play;
            }
            set
            {
                _Play = value;
            }
        }
        public Boolean NotPlay
        {
            get
            {
                return _NotPlay;
            }
            set
            {
                _NotPlay = value;
            }
        }
        [DataMember(Name = "FullName")]
        public String FullName
        {
            get
            {
                return _FullName;
            }
            set
            {
                _FullName = value;
            }
        }
        [DataMember(Name = "Lang")]
        public Int32 Lang
        {
            get
            {
                return _Lang;
            }
            set
            {
                _Lang = value;
            }
        }
        [DataMember(Name = "IsDeleted")]
        public Boolean IsDeleted
        {
            get
            {
                return _IsDeleted;
            }
            set
            {
                _IsDeleted = value;
            }
        }
        public Boolean NotIsDeleted
        {
            get
            {
                return _NotIsDeleted;
            }
            set
            {
                _NotIsDeleted = value;
            }
        }
        #endregion
    }
}