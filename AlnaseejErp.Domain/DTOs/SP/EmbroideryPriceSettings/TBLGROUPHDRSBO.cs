using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class TBLGROUPHDRSBO
    {

        public TBLGROUPHDRSBO()
        {

        }

        public TBLGROUPHDRSBO(TBLGROUPHDRSBO ObjTBLGROUPHDRSBO)
        {
            this.GROUPID = ObjTBLGROUPHDRSBO.GROUPID;
            this.GROUPNAME = ObjTBLGROUPHDRSBO.GROUPNAME;
            this.GROUPNAMEARABIC = ObjTBLGROUPHDRSBO.GROUPNAMEARABIC;
            this.DECRIPTION = ObjTBLGROUPHDRSBO.DECRIPTION;
            this.DESCRIPTIONARABIC = ObjTBLGROUPHDRSBO.DESCRIPTIONARABIC;
            this.Active = ObjTBLGROUPHDRSBO.Active;
            this.IsDeleted = ObjTBLGROUPHDRSBO.IsDeleted;
        }

        /// <summary>
        /// Summary description for TBLGROUPHDRSBO
        /// </summary>
        #region Private Variables
        private Int32 _GROUPID;
        private String _GROUPNAME;
        private String _GROUPNAMEARABIC;
        private String _DECRIPTION;
        private String _DESCRIPTIONARABIC;
        private Boolean _Active;
        private Boolean _IsDeleted;

        #endregion

        #region Public Search Variables
        public Boolean SearchGROUPID = false;
        public Boolean SearchGROUPNAME = false;
        public Boolean SearchGROUPNAMEARABIC = false;
        public Boolean SearchDECRIPTION = false;
        public Boolean SearchDESCRIPTIONARABIC = false;
        public Boolean SearchActive = false;
        public Boolean SearchIsDeleted = false;
        public Int32 SearchTopX = 0;

        #endregion

        #region Public Properties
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
        public String GROUPNAME
        {
            get
            {
                return _GROUPNAME;
            }
            set
            {
                _GROUPNAME = value;
            }
        }
        public String GROUPNAMEARABIC
        {
            get
            {
                return _GROUPNAMEARABIC;
            }
            set
            {
                _GROUPNAMEARABIC = value;
            }
        }
        public String DECRIPTION
        {
            get
            {
                return _DECRIPTION;
            }
            set
            {
                _DECRIPTION = value;
            }
        }
        public String DESCRIPTIONARABIC
        {
            get
            {
                return _DESCRIPTIONARABIC;
            }
            set
            {
                _DESCRIPTIONARABIC = value;
            }
        }
        public Boolean Active
        {
            get
            {
                return _Active;
            }
            set
            {
                _Active = value;
            }
        }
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

        #endregion
    }
}