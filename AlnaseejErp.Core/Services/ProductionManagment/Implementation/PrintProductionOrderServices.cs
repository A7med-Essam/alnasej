using AlnaseejErp.Core.Services.ProductionManagment.Abstraction;
using AlnaseejErp.Domain.Abstraction.MainSystem;
using AlnaseejErp.Domain.Abstraction.ProductionManagement;
using AlnaseejErp.Domain.Abstraction.ProductManagement;
using AlnaseejErp.Domain.Abstraction.SalesManagment;
using AlnaseejErp.Domain.DTOs.ProductionManagement;
using AlnaseejErp.Domain.DTOs.ProductionManagement.PrintProductionOrder.productionOrderXML;
using AlnaseejErp.Domain.DTOs.SP.PrintProductionOrder;
using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Configuration;
using AlnaseejErp.Shared.DTOs;
using AlnaseejErp.Shared.Enum;
using AlnaseejErp.Shared.Helpers;
using AlnaseejErp.Shared.UnitOfWork;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AlnaseejErp.Core.Services.ProductionManagment.Implementation
{
    public class PrintProductionOrderServices : IPrintProductionOrderServices
    {
        private readonly ISPProductionManagementRepository _sPProductionManagementRepository;
        private readonly ITransOutHdrRepository _transOutHdrRepository;
        private readonly ITransOutDtlRepository _transOutDtlRepository;
        private readonly ITransOutManRepository _transOutManRepository;
        private readonly ICompanySettingRepository _companySettingRepository;
        private readonly IProductionOrderStatusRepository _productionOrderStatusRepository;
        private readonly IManOrderHdrRepository _manOrderHdrRepository;
        private readonly IManItemForProductionRepository _manItemForProductionRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IFabricTypeRepository _fabricTypeRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;

        public PrintProductionOrderServices(ISPProductionManagementRepository sPProductionManagementRepository,
            ITransOutHdrRepository transOutHdrRepository,
            ITransOutDtlRepository transOutDtlRepository,
            ITransOutManRepository transOutManRepository,
            ICompanySettingRepository companySettingRepository,
            IProductionOrderStatusRepository productionOrderStatusRepository,
            IManOrderHdrRepository manOrderHdrRepository,
            IManItemForProductionRepository manItemForProductionRepository,
            IItemRepository itemRepository,
            ICompanyRepository companyRepository,
            ICustomerRepository customerRepository,
            IFabricTypeRepository fabricTypeRepository,
            IMapper mapper,
            IUnitOfWork uow)
        {
            _sPProductionManagementRepository = sPProductionManagementRepository;
            _transOutHdrRepository = transOutHdrRepository;
            _transOutDtlRepository = transOutDtlRepository;
            _transOutManRepository = transOutManRepository;
            _companySettingRepository = companySettingRepository;
            _productionOrderStatusRepository = productionOrderStatusRepository;
            _manOrderHdrRepository = manOrderHdrRepository;
            _companyRepository = companyRepository;
            _itemRepository = itemRepository;
            _customerRepository = customerRepository;
            _fabricTypeRepository = fabricTypeRepository;
            _manItemForProductionRepository = manItemForProductionRepository;
            _mapper = mapper;
            _uow = uow;
        }

        #region  Utilties 
        private Variations EvaluateVariations(TblTransOutDtl model, ICollection<TblTransOutMan> modelsizes, Company company, CompanySetting companySetting, ICollection<TblModelTypeDetail> ModelTypeDetails)
        {

            var query = from manItemForProductionHdr in _manItemForProductionRepository.GetAll()
                        join tblItem in _itemRepository.GetAll() on manItemForProductionHdr.ItemId equals tblItem.FId
                        where manItemForProductionHdr.FPosted == true
                           && manItemForProductionHdr.FActive == true
                           && manItemForProductionHdr.FDeleted == false
                           && tblItem.FActive == true
                           && tblItem.FDeleted == false
                        orderby manItemForProductionHdr.HdrId
                        select new
                        ManItemForProductionHdr()
                        {
                            CutterItemNo = manItemForProductionHdr.CutterItemNo,
                            PlotterItemNo = manItemForProductionHdr.PlotterItemNo,
                            Saudi = manItemForProductionHdr.Saudi
                        };

            ManItemForProductionHdr manItemForProductionModel = query.FirstOrDefault();
            var bodyMeasurementFitTypes = _sPProductionManagementRepository.GetAllBodyMeasurementFitTypes().FirstOrDefault(x => x.Id == model.FParentItem);
            var thobeLengthLevelTypes = _sPProductionManagementRepository.ThobeLengthLevelTypes().FirstOrDefault(x => x.Id == model.TaskedBefore);
            Variations output = new Variations();
            string thobeType = "";
            var halfMeasurements = companySetting.HalfMeasurements == true ? 2 : 1;
            //FrontLength
            var frontLength = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Lenght) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Lenght).FValue : 0;
            // Waist
            var waist = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Waist) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Waist).FValue * company.MeasurementsType * halfMeasurements : 0;
            // HalfWaist
            var halfWaist = waist / 2;
            // QuarterWaist
            var quarterWaist = waist / 4;
            // Shoulder
            var shoulder = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Shoulder) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Shoulder).FValue * company.MeasurementsType : 0;
            //FrontChest
            var frontChest = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Chest) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Chest).FValue * company.MeasurementsType : 0;
            //HalfFrontChest
            var halfFrontChest = frontChest / 2;
            //StyleAthlete
            var styleAthlete = quarterWaist - halfFrontChest;
            if (companySetting.OneStyle)
            {
                if (frontLength > companySetting.OneStyleChildrenLength)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Thobe Regular Finish"

                    });
                }
                else
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "children thobe"

                    });

                }
            }
            else
            {
                if (companySetting.BodyMeasurements == true)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = bodyMeasurementFitTypes.XmlValue

                    });
                    thobeType = bodyMeasurementFitTypes.XmlValue;

                }
                else
                {
                    if (manItemForProductionModel.Saudi)
                    {

                        // Front Length
                        double frontLengthSize = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Lenght) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Lenght).FValue : 0;
                        double thobeHipSize = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Hips) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Hips).FValue : 0;
                        double thobeWaistSize = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Waist) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Waist).FValue : 0;

                        if ((frontLengthSize * company.MeasurementsType) <= 120)
                        {
                            if ((frontLengthSize * company.MeasurementsType) <= 120 && thobeHipSize == 0)
                            {
                                output.VariationDtls.Add(new Variation
                                {
                                    Name = "CHILDREN WITHOUT HIP"

                                });
                                thobeType = "CHILDREN WITHOUT HIP";
                            }
                            else if ((frontLengthSize * company.MeasurementsType) <= 120 && thobeHipSize > 0)
                            {
                                output.VariationDtls.Add(new Variation
                                {
                                    Name = "Small Size Fit"

                                });
                                thobeType = "Small Size Fit";
                            }
                        }
                        else
                        {
                            // Waist >= 68.5 And Resller = 10018
                            if ((thobeWaistSize >= 68.5 && thobeHipSize > 0))
                            {
                                output.VariationDtls.Add(new Variation
                                {
                                    Name = "THOBE NORMAL SIZE"

                                });
                                thobeType = "THOBE NORMAL SIZE";
                            }
                            else if (thobeWaistSize >= 68.5 && frontLengthSize == 0)
                            {
                                output.VariationDtls.Add(new Variation
                                {
                                    Name = "THOBE NORMAL WITHOUT HIP"

                                });
                                thobeType = "THOBE NORMAL WITHOUT HIP";
                            }

                            else
                            {
                                // Hips = 0 Or Hips > 0
                                if (thobeHipSize == 0 && styleAthlete >= (float)companySetting.ThobeType)
                                {
                                    output.VariationDtls.Add(new Variation
                                    {
                                        Name = "BIG SIZE WITHOUT HIP"

                                    });

                                    thobeType = "BIG SIZE WITHOUT HIP";
                                }
                                else if (thobeHipSize == 0 && styleAthlete < (float)companySetting.ThobeType)
                                {
                                    output.VariationDtls.Add(new Variation
                                    {
                                        Name = "FITNESS WITHOUT HIP"

                                    });

                                    thobeType = "FITNESS WITHOUT HIP";
                                }
                                else if (frontLengthSize > 0 && styleAthlete >= (float)companySetting.ThobeType)
                                {
                                    output.VariationDtls.Add(new Variation
                                    {
                                        Name = "Big size"

                                    });
                                    thobeType = "Big size";
                                }
                                else if (thobeHipSize > 0 && styleAthlete < (float)companySetting.ThobeType)
                                {
                                    output.VariationDtls.Add(new Variation
                                    {
                                        Name = "Style Athlete"

                                    });
                                    thobeType = "Style Athlete";
                                }
                            }
                        }

                    }
                    // Tbobe Type Imarati, Kuaiti, Ghazawi(Bahrini), Qatari not for now 
                    else
                    {


                    }


                }

            }

            // Thobe Variations
            foreach (var item in ModelTypeDetails)
            {
                if(item.XmlValue!=null)
                output.VariationDtls.Add(new Variation
                {
                    Name = item.XmlValue

                });

            }

            if (companySetting.OneStyle)
            {
                output.VariationDtls.Add(new Variation
                {
                    Name = "blend standart"

                });
            }
            double downShoulderSize = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Down_Shoulder) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Down_Shoulder).FValue : 0;

            if (!companySetting.OneStyle && downShoulderSize != 0)
            {
                if (downShoulderSize <= 15)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Shoulder 14"

                    });
                }

                if (downShoulderSize >= 16 && downShoulderSize <= 17)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Shoulder 16"

                    });
                }

                if (downShoulderSize >= 18 && downShoulderSize <= 19)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Shoulder 18"

                    });
                }

                if (downShoulderSize >= 20 && downShoulderSize <= 21)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Shoulder 20"

                    });
                }

                if (downShoulderSize >= 22 && downShoulderSize <= 23)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Shoulder 22"

                    });
                }

                if (downShoulderSize >= 24 && downShoulderSize <= 25)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Shoulder 24"

                    });
                }

                if (downShoulderSize > 25)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = "Shoulder 26"

                    });
                }

                if (companySetting.BodyMeasurements)
                {
                    output.VariationDtls.Add(new Variation
                    {
                        Name = thobeLengthLevelTypes.XmlValue

                    });

                }
            }

            // End Variations


            return output;
        }


        private Programs EvaluatePrograms(ICollection<TblTransOutMan> modelsizes, Company company)
        {
            Programs output = new();
            double programValue = 1;
            if (modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Kabak_Width) != null)
                programValue = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Kabak_Width).FValue == 0 ? 20 : (int)(modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Kabak_Width)?.FValue * company.MeasurementsType * 10); //cuff measurement 

            output.ProgramDtls.Add(new Program()
            {
                Type = "RealNumber",
                VariationName = "Cuff Individuel Hight",
                Value = programValue

            }
           );
            return output;
        }
        private Measurements EvaluateMeasurements(CompanySetting companySetting, Company company, ICollection<TblTransOutMan> modelsizes)
        {
            Measurements output = new();
            output.BasicSize = "60 XL"; //static    
            //var query = from manItemForProductionHdr in _manItemForProductionRepository.GetAll()
            //            join tblItem in _itemRepository.GetAll() on manItemForProductionHdr.ItemId equals tblItem.FId
            //            where manItemForProductionHdr.FPosted == true
            //               && manItemForProductionHdr.FActive == true
            //               && manItemForProductionHdr.FDeleted == false
            //               && tblItem.FActive == true
            //               && tblItem.FDeleted == false
            //            orderby manItemForProductionHdr.HdrId
            //            select new
            //            ManItemForProductionHdr()
            //            {
            //                CutterItemNo = manItemForProductionHdr.CutterItemNo,
            //                PlotterItemNo = manItemForProductionHdr.PlotterItemNo,
            //                Saudi = manItemForProductionHdr.Saudi
            //            };
            //ManItemForProductionHdr model = query.FirstOrDefault();
            var fronChestSize = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Chest) != null ? modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Front_Chest).FValue : 0;
            if (companySetting.OneStyle)
            {
                output.MeasurementTableName = "zakhrafa size";
            }
            else
            {
                if (fronChestSize == 0)
                {
                    output.MeasurementTableName = "thobe regular finish ";
                }
                else if (fronChestSize > 0)
                {
                    output.MeasurementTableName = "Big size";
                }


            }
            foreach (var sizeitem in modelsizes)
            {
                output.TypeDls.Add(new Domain.DTOs.ProductionManagement.PrintProductionOrder.productionOrderXML.Type()
                {
                    Abbreviation = sizeitem.Property.XmlAbbreviation,
                    Name = sizeitem.Property.XmlName,
                    Value = (companySetting.OneStyle == true || companySetting.HalfMeasurements == false) ? sizeitem.FValue * company.MeasurementsType : sizeitem.FValue * company.MeasurementsType * 2
                });

            }

            return output;
        }
        private int GetItemNumber(long transoutDtlItemId, Company company, XmlTypeEnum xmlType)
        {
            //dependable on whether 
            var query = from manItemForProductionHdr in _manItemForProductionRepository.GetAll()
                        join tblItem in _itemRepository.GetAll() on manItemForProductionHdr.ItemId equals tblItem.FId
                        where manItemForProductionHdr.FPosted == true
                           && manItemForProductionHdr.FActive == true
                           && manItemForProductionHdr.FDeleted == false
                           && tblItem.FActive == true
                           && tblItem.FDeleted == false
                        orderby manItemForProductionHdr.HdrId
                        where tblItem.FId==transoutDtlItemId
                        select new
                        ManItemForProductionHdr()
                        {
                            CutterItemNo = manItemForProductionHdr.CutterItemNo,
                            PlotterItemNo = manItemForProductionHdr.PlotterItemNo,
                            Saudi = manItemForProductionHdr.Saudi
                        };

            ManItemForProductionHdr model = query.FirstOrDefault();

            var Saudi = model.Saudi;//TODO : Add saudi check
            if (company.Plotter == true && company.Cutter == false)
            {
                return model.PlotterItemNo;
            }
            if (company.Plotter == false && company.Cutter == true)
            {
                return model.CutterItemNo;
            }
            else if (company.Plotter == true && company.Cutter == true)
            {
                if (xmlType == XmlTypeEnum.clutter)
                {
                    return model.CutterItemNo;
                }
                if (xmlType == XmlTypeEnum.plotter)
                {
                    return model.PlotterItemNo;
                }
            }
            return 0;

        }
              private string getFabricType(int fUnitID, ICollection<TblTransOutMan> modelsizes)
        {
            //TODO : Have a look with legacy system 

            string fabricType = "";
            if (modelsizes == null || modelsizes.Count == 0)
                throw new BusinessException(StatusCodes.Status400BadRequest,ErrorMessages.Invalid_Data);//todo add exception Message
            long itemId = modelsizes.FirstOrDefault(x => x.PropertyId == (int)ManItemPropertyEnum.Thobe_Waist).FItemId;
            var fabricItem = _itemRepository.Get(i => i.FId == itemId);
            var raward = fabricItem?.RawYard;

            if (raward.HasValue && raward > 0)
            {
                fabricType = _fabricTypeRepository.Get(x => x.Id == fabricItem.RawYard) != null ? _fabricTypeRepository.Get(x => x.Id == fabricItem.RawYard).Color.ToString() : "0";
            }
            return fabricType;
        }
        private double GetFabricWidth(CompanySetting companySetting, Company company, XmlTypeEnum xmlType, List<TblTransOutDtlmodelTypeDtl> tblTransOutDtlmodelTypeDtls, int fUnitID)
        {
            double fabricWidth = 0;
            //plotter condition
            if ((company.Plotter == true && company.Cutter == false) || xmlType == XmlTypeEnum.plotter)
            {
                 fabricWidth = Convert.ToDouble(companySetting.PlotterWidth);

            }
           
            ////evaluate fabicwidth when not plotter 
            //var fabricWidthId = Convert.ToDouble(ItemDesc[14]);
            //fabit

            //var fabricItem = _itemRepository.Get(i => i.FId == fabricWidthId);

            //if ((fUnitID == 6 && ItemDesc[14] != "0") || (fUnitID == 11 && ItemDesc[7] != "0"))
            //{
            //    return fabricWidth = ((float)(fabricItem.FabricWidth) - 2) * 10; // (fabricItem.FabricWidth) - 2) safty of 2 and convert to mil

            //    // if (fabricWidth > 0) { return fabricWidth = Math.Round(fabricWidth); };
            //}


            //if (fUnitID == (int)MeasurementTypesEnum.Thobe && ItemDesc[14] == "0")// ItemDesc[14] قماش خارجي   ( fUnitID == 6  for tblSlsUnits 6 thobe )
            //{
            //    var fabricType = _fabricTypeRepository.GetAll().FirstOrDefault(f => f.Id == Convert.ToInt32(ItemDesc[16]));
            //    return fabricWidth = fabricType.FabricWidth;

            //}

            //else if (fUnitID == 11 && ItemDesc[7] == "0")
            //{
            //    var fabricType = _fabricTypeRepository.GetAll().FirstOrDefault(f => f.Id == Convert.ToInt32(ItemDesc[9]));
            //    return fabricWidth = fabricType.FabricWidth;

            //}


            return fabricWidth;
        }
        private void XMLUpdateTransoutHdrAsExported(long tbltransoutHdrId)
        {
            //TODO : count the xmlcount
            var entity = _transOutHdrRepository.Get(t => t.FId == tbltransoutHdrId);
            if (entity == null)
            {
                return;
            }
            entity.XmlPrint = true;
            return;
        }
        private void XMLUpdateModelAsExported(long tbltransoutDtlId)
        {
            var entity = _transOutDtlRepository.GetAll().FirstOrDefault(t => t.FId == tbltransoutDtlId);
            if (entity == null)
            {
                return;
            }
            entity.XmlCount++;

        }
        #endregion

        public PaginationObject<SP_GetNewProductionDto> GetNewProductionOrders(int pageNum, int pageSize)
        {
            var res = _sPProductionManagementRepository.GetNewProductionOrders(pageNum, pageSize);
            return Shared.Helpers.PaginationHelper.Create(res.AsQueryable(), pageNum, pageSize);

        }

        public async Task<bool> ChangeSize(int transOutHdrID)
        {
            try
            {
                var transOutHdrEntity = await _transOutHdrRepository.GetAsync(transOut => transOut.FId == transOutHdrID);
                if (transOutHdrEntity != null)
                {
                    transOutHdrEntity.Lomar = Convert.ToInt32(ProductionOrderActions.ChangeSize);
                    await _transOutHdrRepository.UpdateAsync(transOutHdrEntity);

                    return await _uow.SaveChangeAsync() > 0;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> Print(int transOutHdrID)
        {
            try
            {
                var transOutHdrEntity = await _transOutHdrRepository.GetAsync(transOut => transOut.FId == transOutHdrID);
                if (transOutHdrEntity != null)
                {
                    transOutHdrEntity.Lomar = Convert.ToInt32(ProductionOrderActions.Print);
                    await _transOutHdrRepository.UpdateAsync(transOutHdrEntity);
                    return await _uow.SaveChangeAsync() > 0;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> CancelPrint(int transOutHdrID)
        {
            try
            {
                var transOutHdrEntity = await _transOutHdrRepository.GetAsync(transOut => transOut.FId == transOutHdrID);
                if (transOutHdrEntity != null)
                {
                    transOutHdrEntity.Lomar = Convert.ToInt32(ProductionOrderActions.CancelPrint);
                    await _transOutHdrRepository.UpdateAsync(transOutHdrEntity);
                    return await _uow.SaveChangeAsync() > 0;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public ShowSizeDto ShowSize(long fId)
        {
            try
            {
                Company company = _companyRepository.Get(x => x.Id == 1);
                ShowSizeDto showSize = null;
                SP_OrderInfoDto OrderInfo = _sPProductionManagementRepository.GetOrderInfo(fId);
                if(OrderInfo != null)
                {
                    showSize = new ShowSizeDto()
                    {
                        OrderInfo = OrderInfo,
                        CustomerSizes = _sPProductionManagementRepository.GetCustomerSizesBySalesOrderId(fId)
                    };

                    double thobeArmHole = 0, thobeFrontLength = 0, sleeveSadaLength = 0, thobeBottom = 0, thobeShoulder = 0, sdFrontLength = 0;

                    // Thobe
                    var thobeSizes = showSize.CustomerSizes.Where(x => x.SizeTypeID == Convert.ToInt32(MeasurementTypesEnum.Thobe)).ToList();
                    for (int i = 0; i < thobeSizes.Count(); i++)
                    {
                        if(thobeSizes[i].PropertyID == Convert.ToInt32(ManItemPropertyEnum.Thobe_Arm_Hole))
                            thobeArmHole = Convert.ToDouble(thobeSizes[i].FValue);

                        if (thobeSizes[i].PropertyID == Convert.ToInt32(ManItemPropertyEnum.S_Sada_Length))
                            sleeveSadaLength = Convert.ToDouble(thobeSizes[i].FValue);

                        if (thobeSizes[i].PropertyID == Convert.ToInt32(ManItemPropertyEnum.Front_Lenght))
                            thobeFrontLength = Convert.ToDouble(thobeSizes[i].FValue);

                        if (thobeSizes[i].PropertyID == Convert.ToInt32(ManItemPropertyEnum.Thobe_Bottom))
                            thobeBottom = Convert.ToDouble(thobeSizes[i].FValue);

                        if (thobeSizes[i].PropertyID == Convert.ToInt32(ManItemPropertyEnum.Thobe_Shoulder))
                            thobeShoulder = Convert.ToDouble(thobeSizes[i].FValue);
                    }

                    // Sedery
                    var sederySizes = showSize.CustomerSizes.Where(x => x.SizeTypeID == Convert.ToInt32(MeasurementTypesEnum.Sedary)).ToList();
                    for (int i = 0; i < sederySizes.Count(); i++)
                    {
                        if (thobeSizes[i].PropertyID == Convert.ToInt32(ManItemPropertyEnum.Sedery_Front_length))
                            sdFrontLength = Convert.ToDouble(sederySizes[i].FValue);
                    }

                    var transOutDtls = _transOutDtlRepository.GetAll(x => x.FTransId == fId)
                                  .Include(x => x.FItem)
                                  .Include(x => x.TblTransOutDtlmodelTypeDtls).ThenInclude(x => x.ModelTypeDtl)
                                  .ToList();

                    OrderItemDto orderItemDto = null;
                    foreach (var transOutDtl in transOutDtls)
                    {
                        TblItem fabric = _itemRepository.Get(item => item.FId == transOutDtl.FabricId);
                        string fabricWidth = "";

                        double A = 0, B = 0, D = 0, C = 0, CC = 0, fabricQuantity = 0;
                        if (fabricWidth != "")
                        {
                            if (transOutDtl.FItem.Fitemtype == 6)
                            {
                                if (company.MeasurementsType == 1)
                                {
                                    A = ((thobeFrontLength * 2.54) + 20 * (thobeShoulder * 2.54)) * 2;
                                    B = ((sleeveSadaLength * 2.54) + 17 * (thobeArmHole * 2.54)) * 2;
                                    D = (thobeBottom * 2.54) - (thobeShoulder * 2.54);
                                    C = ((sdFrontLength * 2.54) + 25 * Convert.ToDouble(D)) * 2;
                                    CC = A + B + C;
                                    fabricQuantity = Math.Round(((CC / (Convert.ToDouble(fabricWidth) * 10))) * Convert.ToDouble(transOutDtl.FQuantity), 2);
                                }
                                else
                                {
                                    A = (thobeFrontLength + 20 * thobeShoulder) * 2;
                                    B = (sleeveSadaLength + 17 * thobeArmHole) * 2;
                                    D = thobeBottom - thobeShoulder;
                                    C = (sdFrontLength + 25 * Convert.ToDouble(D)) * 2;
                                    CC = A + B + C;
                                    fabricQuantity = Math.Round(((CC / (Convert.ToDouble(fabricWidth) * 10))) * Convert.ToDouble(transOutDtl.FQuantity), 2);
                                }
                            }
                        }
                        else
                        {
                            fabricQuantity = 0;
                        }

                        orderItemDto = new OrderItemDto()
                        {
                            ItemId = transOutDtl.FItemId,
                            Quantity = transOutDtl.FQuantity,
                            FName = transOutDtl.FItem.FName,
                            FNameA = transOutDtl.FItem.FNameA,
                            ThobeDescription = transOutDtl.ThobeDescription,
                            ModelId = transOutDtl.ModelId,
                            UnitId = transOutDtl.FUnitId,
                            PriceYard = transOutDtl.FItem.PriceYard,
                            FabricWidth = transOutDtl.FItem.FabricWidth,
                            FabricId = transOutDtl.FabricId,
                            FTransId = transOutDtl.FTransId,
                            Image = transOutDtl.FItem.ItemPicPath,
                            Seq = transOutDtl.Seq,
                            WebSize = transOutDtl.Websize,
                            FabricName = fabric != null ? fabric.FName : "",
                            FabricNameA = fabric != null ? fabric.FNameA : "",
                            FabricQty = fabricQuantity,
                            ItemModelTypeDetails = transOutDtl.TblTransOutDtlmodelTypeDtls
                            .Select(model => new ItemModelTypeDetail()
                            {
                                ModelTypeId = model.Id,
                                ModelTypeDtlId = model.ModelTypeDtl.ModelTypeId,
                                ModelTypeDtlName = model.ModelTypeDtl.Name,
                                ModelTypeDtlNameA = model.ModelTypeDtl.NameA,
                                ModelTypeDtlImage = model.ModelTypeDtl.ImageUrl
                            }).ToList()
                        };

                        showSize.OrderItems.Add(orderItemDto);
                    }               
                }

                return showSize;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        // this is only for thobe for now 
        public async Task<bool> ExportProductionOrderXML(AutoCuttingModelDto autoCuttingModel)
        {

            try
            {
                // manufacturing Order 
                var manOrderHdr = await _manOrderHdrRepository.GetAll()
                    .Include(manorderhdr => manorderhdr.ManOrderDtls)// manufacturing  order details 
                     .Where(manorderhdr => manorderhdr.HdrId == autoCuttingModel.ManOrderId)
                     .AsNoTracking().SingleOrDefaultAsync();

                if (manOrderHdr == null)
                    throw new BusinessException(StatusCodes.Status400BadRequest,ErrorMessages.Error_NotFound_Order);

                //sales Order 
                var transOutHdr = await _transOutHdrRepository.GetAll()
                        .Include(transouthdr => transouthdr.TblTransOutDtls)
                             .ThenInclude(TransOutDtl => TransOutDtl.TblTransOutDtlmodelTypeDtls)
                                .ThenInclude(modeltypedtl => modeltypedtl.ModelTypeDtl)
                        .Include(transouthdr => transouthdr.TblTransOutDtls)
                             .ThenInclude(TransOutDtl => TransOutDtl.TblTransOutMen)
                                .ThenInclude(tblTransOutMan => tblTransOutMan.Property)
                    .Where(transouthdr => transouthdr.FId == manOrderHdr.SalesOrderId)
                    .AsNoTracking().SingleOrDefaultAsync();

                if (transOutHdr == null || transOutHdr.TblTransOutDtls == null || transOutHdr.TblTransOutDtls.Count == 0)
                    throw new BusinessException(StatusCodes.Status400BadRequest,ErrorMessages.Error_NotFound_Order);



                var company = _companyRepository.Get(x => !x.IsDeleted);
                var companySetting = _companySettingRepository.Get(x => !x.IsDeleted && x.Active);

                // Get the path from the config file (appsettings.json)
                IConfigurationRoot root = AppSettingsReader.ReadConfigurationFromAppSettings();
                int index = 1;
                foreach (var model in transOutHdr.TblTransOutDtls)
                {

                    OrderMaster ordermaster = new()
                    {
                        // index : is the model index if there is more than one model in the order 
                        // inc : is the manual incrmental of how many this production order is xml generated  
                        // Number = "Reseller-productionOrederId-index-inc"
                        Number = $"{company.Reseller}-{manOrderHdr.HdrId}-{index}-{++model.XmlCount}",
                        Reseller = company.Reseller,//wich is the mentioned Reseller 
                        OrderDate = manOrderHdr.FDate.ToString("dd'/'MM'/'yyyy HH:mm:ss"),
                        Reference = $"From {company.EnglishName}",//is the company name will be like that $"From {CompanyName}"
                        Remarks = new Remarks(),// is useless object for now let it empty 

                    };

                    //which has one order all time 
                    var orders = new Orders();

                    var order = new Order();
                    order.Number = $"{company.Reseller}-{manOrderHdr.HdrId}-{index}-{model.XmlCount}";
                    order.OrderDate = manOrderHdr.FDate.ToString("dd'/'MM'/'yyyy HH:mm:ss");

                    //single object all the time 
                    order.Item = new Item()
                    {
                        Number = GetItemNumber(model.FItemId, company, autoCuttingModel.XmlType),
                        Quantity = 1,//always static with one
                    };

                    //single object all the time 
                    order.Fabric = new Fabric()
                    {

                        Number = 100,//static
                        Color = getFabricType(model.FUnitId, model.TblTransOutMen),
                        Width = GetFabricWidth(companySetting, company, autoCuttingModel.XmlType, model.TblTransOutDtlmodelTypeDtls.ToList(), model.FUnitId),
                    };
                    

                    order.Variations = EvaluateVariations(model, model.TblTransOutMen, company, companySetting, model.TblTransOutDtlmodelTypeDtls.Select(x => x.ModelTypeDtl).ToList());


                    order.Programs = EvaluatePrograms(modelsizes: model.TblTransOutMen, company: company);

                    order.Measurements = EvaluateMeasurements(companySetting, company, model.TblTransOutMen);

                    orders.Order = order;
                    ordermaster.Orders = orders;

                    //fileName for this company 
                    string fileName = $"{company.EnglishName}-{company.Reseller}-{manOrderHdr.HdrId}-{index}-{model.XmlCount}";
                    // beginnig serializer  
                    XmlSerializer writer = new(typeof(OrderMaster));
                    var path = root["ProductionOrderXML:XMLPath"] + fileName + ".xml";
                    //openning  new file writer to write in 
                    FileStream file = System.IO.File.Create(path);
                    writer.Serialize(file, ordermaster, ordermaster.Namespaces);
                    file.Close();

                    index++;
                    //TODO: increment xml count by one
                    XMLUpdateModelAsExported(tbltransoutDtlId: model.FId);
                }
                XMLUpdateTransoutHdrAsExported(tbltransoutHdrId: transOutHdr.FId);

                return await _uow.SaveChangeAsync() > 0;

            }
            catch (Exception ex)
            {
                if (ex is BusinessException businessException)
                    throw;
                throw new BusinessException(StatusCodes.Status400BadRequest,ErrorMessages.Cant_Export_File);
            }
        }
    }
}
