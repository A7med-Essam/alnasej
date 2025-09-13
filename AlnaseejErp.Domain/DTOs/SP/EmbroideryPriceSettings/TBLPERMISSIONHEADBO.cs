using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class TBLPERMISSIONHEADBO
    {

        public TBLPERMISSIONHEADBO()
        {

        }

        public TBLPERMISSIONHEADBO(TBLPERMISSIONHEADBO ObjTBLPERMISSIONHEADBO)
        {
            this.HEADID = ObjTBLPERMISSIONHEADBO.HEADID;
            this.HEADNAME = ObjTBLPERMISSIONHEADBO.HEADNAME;
            this.HEADNAMEA = ObjTBLPERMISSIONHEADBO.HEADNAMEA;
            this.HEADPARENTID = ObjTBLPERMISSIONHEADBO.HEADPARENTID;
            this.HEADURL = ObjTBLPERMISSIONHEADBO.HEADURL;
            this.STATUSID = ObjTBLPERMISSIONHEADBO.STATUSID;
            this.Sname = ObjTBLPERMISSIONHEADBO.Sname;
        }

        /// <summary>
        /// Summary description for TBLPERMISSIONHEADBO
        /// </summary>
        #region Private Variables
        private Int32 _HEADID;
        private String _HEADNAME;
        private String _HEADNAMEA;
        private Int32 _HEADPARENTID;
        private String _HEADURL;
        private Int32 _STATUSID;
        private String _Sname;
        #endregion

        #region Public Search Variables
        public Boolean SearchHEADID = false;
        public Boolean SearchHEADNAME = false;
        public Boolean SearchHEADNAMEA = false;
        public Boolean SearchHEADPARENTID = false;
        public Boolean SearchHEADURL = false;
        public Boolean SearchSTATUSID = false;
        public Boolean SearchSname = false;
        public Int32 SearchTopX = 0;
        #endregion

        #region Public Properties
        public Int32 HEADID
        {
            get
            {
                return _HEADID;
            }
            set
            {
                _HEADID = value;
            }
        }
        public String HEADNAME
        {
            get
            {
                return _HEADNAME;
            }
            set
            {
                _HEADNAME = value;
            }
        }
        public String HEADNAMEA
        {
            get
            {
                return _HEADNAMEA;
            }
            set
            {
                _HEADNAMEA = value;
            }
        }
        public Int32 HEADPARENTID
        {
            get
            {
                return _HEADPARENTID;
            }
            set
            {
                _HEADPARENTID = value;
            }
        }
        public String HEADURL
        {
            get
            {
                return _HEADURL;
            }
            set
            {
                _HEADURL = value;
            }
        }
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
        public String Sname
        {
            get
            {
                return _Sname;
            }
            set
            {
                _Sname = value;
            }
        }
        #endregion

    }
}
