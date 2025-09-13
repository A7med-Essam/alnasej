using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class UserBranchesBO
    {

        /// <summary>
        /// Summary description for UserBranchesBO
        /// </summary>
        #region Private Variables
        private Int32 _UserID;
        private Int32 _BranchID;
        private Boolean _Bind;

        #endregion

        #region Public Search Variables
        public Boolean SearchUserID = false;
        public Boolean SearchBranchID = false;
        public Boolean SearchBind = false;
        public Int32 SearchTopX = 0;

        #endregion

        #region Public Properties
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
        public Boolean Bind
        {
            get
            {
                return _Bind;
            }
            set
            {
                _Bind = value;
            }
        }

        #endregion

    }
}
