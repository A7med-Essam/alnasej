using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class UserPrivilegesBO
    {
        public UserPrivilegesBO()
        {

        }

        public UserPrivilegesBO(UserPrivilegesBO ObjUserPrivilegesBO)
        {
            this.ID = ObjUserPrivilegesBO.ID;
            this.UserID = ObjUserPrivilegesBO.UserID;
            this.PageID = ObjUserPrivilegesBO.PageID;
            this.NewFunction = ObjUserPrivilegesBO.NewFunction;
            this.EditFunction = ObjUserPrivilegesBO.EditFunction;
            this.SaveFunction = ObjUserPrivilegesBO.SaveFunction;
            this.PostFunction = ObjUserPrivilegesBO.PostFunction;
            this.DeleteFunction = ObjUserPrivilegesBO.DeleteFunction;
            this.CancelFunction = ObjUserPrivilegesBO.CancelFunction;
            this.SearchFunction = ObjUserPrivilegesBO.SearchFunction;
            this.PrintFunction = ObjUserPrivilegesBO.PrintFunction;
            this.RejectFunction = ObjUserPrivilegesBO.RejectFunction;
        }

        /// <summary>
        /// Summary description for UserPrivilegesBO
        /// </summary>
        #region Private Variables
        private Int32 _ID;
        private Int32 _UserID;
        private Int32 _PageID;
        private Boolean _NewFunction;
        private Boolean _EditFunction;
        private Boolean _SaveFunction;
        private Boolean _PostFunction;
        private Boolean _DeleteFunction;
        private Boolean _CancelFunction;
        private Boolean _SearchFunction;
        private Boolean _PrintFunction;
        private Boolean _RejectFunction;
        #endregion

        #region Public Search Variables
        public Boolean SearchID = false;
        public Boolean SearchUserID = false;
        public Boolean SearchPageID = false;
        public Boolean SearchNewFunction = false;
        public Boolean SearchEditFunction = false;
        public Boolean SearchSaveFunction = false;
        public Boolean SearchPostFunction = false;
        public Boolean SearchDeleteFunction = false;
        public Boolean SearchCancelFunction = false;
        public Boolean SearchSearchFunction = false;
        public Boolean SearchPrintFunction = false;
        public Boolean SearchRejectFunction = false;
        public Int32 SearchTopX = 0;
        #endregion

        #region Public Properties
        public Int32 ID
        {
            get
            {
                return _ID;
            }
            set
            {
                _ID = value;
            }
        }
        public Int32 UserID
        {
            get
            {
                return _UserID;
            }
            set
            {
                _UserID = value;
            }
        }
        public Int32 PageID
        {
            get
            {
                return _PageID;
            }
            set
            {
                _PageID = value;
            }
        }
        public Boolean NewFunction
        {
            get
            {
                return _NewFunction;
            }
            set
            {
                _NewFunction = value;
            }
        }
        public Boolean EditFunction
        {
            get
            {
                return _EditFunction;
            }
            set
            {
                _EditFunction = value;
            }
        }
        public Boolean SaveFunction
        {
            get
            {
                return _SaveFunction;
            }
            set
            {
                _SaveFunction = value;
            }
        }
        public Boolean PostFunction
        {
            get
            {
                return _PostFunction;
            }
            set
            {
                _PostFunction = value;
            }
        }
        public Boolean DeleteFunction
        {
            get
            {
                return _DeleteFunction;
            }
            set
            {
                _DeleteFunction = value;
            }
        }
        public Boolean CancelFunction
        {
            get
            {
                return _CancelFunction;
            }
            set
            {
                _CancelFunction = value;
            }
        }
        public Boolean SearchFunction
        {
            get
            {
                return _SearchFunction;
            }
            set
            {
                _SearchFunction = value;
            }
        }
        public Boolean PrintFunction
        {
            get
            {
                return _PrintFunction;
            }
            set
            {
                _PrintFunction = value;
            }
        }
        public Boolean RejectFunction
        {
            get
            {
                return _RejectFunction;
            }
            set
            {
                _RejectFunction = value;
            }
        }
        #endregion
    }
}