using AlnaseejErp.Domain.Entities;
using AlnaseejErp.Shared.Enum;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlnaseejErp.Domain.Seed
{
    public static class SeedDefaults
    {
        public static async void SeedDb(this IApplicationBuilder app, bool development = false)
        {
            using (var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
            using (var context = serviceScope.ServiceProvider.GetService<ERP_TestContext>())
            {
                if (development)
                {
                    await SeedModelTypeDefaults(context);
                    context.SaveChanges();

                    await SeedModelTypeDetailsDefaults(context);
                    context.SaveChanges();
                }
            }
        }


        private static async Task SeedModelTypeDefaults(ERP_TestContext context)
        {
            var dbModelTypeSerials = await context.TblModelTypes.Select(x => x.Serial).ToListAsync();

            var modelTypesList = new List<TblModelType>()
                {
                    new(){Serial=(int)ModelTypeEnum.CuffType,NameA="نوع الكف",Name="Cuff Type",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeEnum.SidePocketType,NameA="نوع الجيب الجانبي",Name="Side Socket Type",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeEnum.TaktakType,NameA=" نوع الطقطق",Name="TaktakType",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeEnum.SleeveType,NameA=" نوع الكم",Name="SleeveType",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeEnum.collarType,NameA=" نوع الياقة",Name="collarType",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeEnum.SleevesJabzourType,NameA="نوع جبزور الكم",Name="SleevesJabzourType",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    //new(){Serial=(int)ModelTypeEnum.KabakType,NameA=" نوع الكبك",Name="KabakType",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeEnum.TatreezType,NameA=" نوع التطريز",Name="TatreezType",IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                };
            await context.Set<TblModelType>().AddRangeAsync(modelTypesList.Where(m => !dbModelTypeSerials.Contains(m.Serial)));

        }
        private static async Task SeedModelTypeDetailsDefaults(ERP_TestContext context)
        {
            var dbModelTypes =await context.TblModelTypes.ToListAsync();
            var dbModelTypeDetailsSerials = await context.TblModelTypeDetails.Select(x => x.Serial).ToListAsync();
            

            //CuffType
            int modelTypeID = dbModelTypes.Single(x=>x.Serial==ModelTypeDetailsStaticClass.CuffTypeId).Id;
            var cuffmodelTypeDetailsList = new List<TblModelTypeDetail>()
                {
                    new(){Serial=(int)ModelTypeDetailsStaticClass.CuffTypesEnum.NoCuff , ModelTypeId= modelTypeID , NameA="بدون كف " , Name="No Cuff" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.CuffTypesEnum.CuffSquare , ModelTypeId=modelTypeID , NameA="بدون مربع" , Name="No Sqaure", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.CuffTypesEnum.CuffCut , ModelTypeId= modelTypeID , NameA=" كف سادة" , Name="Cuff Cut" , IsActive=true , IsDeleted=false , CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.CuffTypesEnum.CuffRound , ModelTypeId= modelTypeID , NameA=" كف دوران" , Name="Cuff Round" , IsActive=true , IsDeleted=false , CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.CuffTypesEnum.CuffDoublSequare , ModelTypeId= modelTypeID , NameA=" كف مربع مضاعف" , Name="Cuff Doubl Sequare" , IsActive=true , IsDeleted=false , CreationDate=DateTime.Now },
                };
            await context.Set<TblModelTypeDetail>().AddRangeAsync(cuffmodelTypeDetailsList.Where(m => !dbModelTypeDetailsSerials.Contains(m.Serial)));

            //SidePocketType
            modelTypeID = dbModelTypes.Single(x => x.Serial == ModelTypeDetailsStaticClass.SidePocketTypeId).Id;
            var sidePocketmodelTypeDetailsList = new List<TblModelTypeDetail>()
                {
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.NoSidePocket ,ModelTypeId= modelTypeID , NameA="بدون جيب جانبي" , Name="No Side Pocket" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocket , ModelTypeId=modelTypeID , NameA="SidePocket" , Name="SidePocket", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketHidden , ModelTypeId= modelTypeID , NameA="Side Pocket Hidden" , Name="Side Pocket Hidden" , IsActive=true , IsDeleted=false , CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketWithSquareJabzour , ModelTypeId=modelTypeID , NameA="Side Pocket With Square Jabzour" , Name="Side Pocket With Square Jabzour", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketWithSplenderJabzour , ModelTypeId=modelTypeID , NameA="Side Pocket With Splender Jabzour" , Name="Side Pocket With Splender Jabzour", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketWithRoundJabzour , ModelTypeId=modelTypeID , NameA="Side Pocket With Round Jabzour" , Name="Side Pocket With Round Jabzour", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketHiddenWithSquareJabzour , ModelTypeId=modelTypeID , NameA="Side Pocket Hidden With Square Jabzour" , Name="Side Pocket Hidden With Square Jabzour", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketHiddenWithSplenderJabzour , ModelTypeId=modelTypeID , NameA="Side Pocket Hidden With Splender Jabzour" , Name="Side Pocket Hidden With Splender Jabzour", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketHiddenWithRoundJabzour , ModelTypeId=modelTypeID , NameA="Side Pocket Hidden With Round Jabzour" , Name="Side Pocket Hidden With Round Jabzour", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketEmaratiAndPakistani , ModelTypeId=modelTypeID , NameA="Side Pocket Emarati And Pakistani" , Name="Side Pocket Emarati And Pakistani", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketHiddenKuwaitiRound , ModelTypeId=modelTypeID , NameA="Side Pocket Hidden Kuwaiti Round" , Name="Side Pocket Hidden Kuwaiti Round", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketKuwaitiRound , ModelTypeId=modelTypeID , NameA="Side Pocket Kuwaiti Round" , Name="Side Pocket Kuwaiti Round", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketKuwaitiSquare , ModelTypeId=modelTypeID , NameA="Side Pocket Kuwaiti Square" , Name="Side Pocket Kuwaiti Square", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SidePocketTypesEnum.SidePocketKuwaitiSplit , ModelTypeId=modelTypeID , NameA="Side Pocket Kuwaiti Split" , Name="Side Pocket Kuwaiti Split", IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },

                };
            await context.Set<TblModelTypeDetail>().AddRangeAsync(sidePocketmodelTypeDetailsList.Where(m => !dbModelTypeDetailsSerials.Contains(m.Serial)));

            //TaktakType
            modelTypeID = dbModelTypes.Single(x => x.Serial == ModelTypeDetailsStaticClass.TaktakTypeId).Id; ;
            var taktakmodelTypeDetailsList = new List<TblModelTypeDetail>()
                {
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TaktakTypesEnum.NoTaktak ,ModelTypeId= modelTypeID , NameA="بدون طقطق " , Name="No Taktak" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TaktakTypesEnum.TaktakButton ,ModelTypeId= modelTypeID , NameA="طقطق زرار" , Name="Taktak Button" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TaktakTypesEnum.TaktakWithButton ,ModelTypeId= modelTypeID , NameA="طقطق مع زرار" , Name="Taktak With Button" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TaktakTypesEnum.TaktakWithoutButton ,ModelTypeId= modelTypeID , NameA="طقطق بدون زرار" , Name="Taktak Without Button" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TaktakTypesEnum.TaktakTarkeba ,ModelTypeId= modelTypeID , NameA="طقطق تركيبة" , Name="Taktak Tarkeba" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                };
            await context.Set<TblModelTypeDetail>().AddRangeAsync(taktakmodelTypeDetailsList.Where(m => !dbModelTypeDetailsSerials.Contains(m.Serial)));

            //sleevesJabzourType    
            modelTypeID = dbModelTypes.Single(x => x.Serial == ModelTypeDetailsStaticClass.SleevesJabzourTypeId).Id;
            var SleevemodelTypeDetailsList = new List<TblModelTypeDetail>()
                {
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleevesJabzourTypesEnum.NoSleevesJabzour ,ModelTypeId= modelTypeID , NameA="بدون" , Name="No Sleeves Jabzour" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleevesJabzourTypesEnum.JabzourSlitSquare ,ModelTypeId= modelTypeID , NameA="جبزور كُم مربع" , Name="Jabzour Slit Square" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleevesJabzourTypesEnum.JabzourSlitSplender ,ModelTypeId= modelTypeID , NameA="جبزور كُم مثلث" , Name="Jabzour Slit Splender" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleevesJabzourTypesEnum.JabzourSlitRound ,ModelTypeId= modelTypeID , NameA="جبزور كُم دائري" , Name="Jabzour Slit Round" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                  
            };
            await context.Set<TblModelTypeDetail>().AddRangeAsync(SleevemodelTypeDetailsList.Where(m => !dbModelTypeDetailsSerials.Contains(m.Serial)));

            //collarType    
            modelTypeID = dbModelTypes.Single(x => x.Serial == ModelTypeDetailsStaticClass.CollarTypeId).Id;
            var collarTypemodelTypeDetailsList = new List<TblModelTypeDetail>()
                {
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.NoCollar ,ModelTypeId= modelTypeID , NameA="سادة" , Name="No Collar" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.CollarSquare ,ModelTypeId= modelTypeID , NameA="ياقة مربعة" , Name="Collar Square" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },                  
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.CollarRound ,ModelTypeId= modelTypeID , NameA="ياقة دائرية" , Name="Collar Round" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.CollarCut ,ModelTypeId= modelTypeID , NameA="ياقة بقصة" , Name="Collar Cut" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.CollarGallabRound ,ModelTypeId= modelTypeID , NameA="ياقة قلاب دائري" , Name="Collar Gallab Round" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.GallabFrench ,ModelTypeId= modelTypeID , NameA="ياقة قلاب فرنسي" , Name="Gallab French" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.ChinesOpenSquare ,ModelTypeId= modelTypeID , NameA="ياقة صيني مفتوحة مربعة" , Name="Chines Open Square" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.ChinesOpenRound ,ModelTypeId= modelTypeID , NameA="ياقة صيني مفتوحة دائرية" , Name="Chines Open Round" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.ChinesOpenCut ,ModelTypeId= modelTypeID , NameA="ياقة صيني مفتوحة بقصة" , Name="Chines Open Cut" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.ChinesCloseSquare ,ModelTypeId= modelTypeID , NameA="ياقة صيني مغلقة مربعة" , Name="Chines Close Square" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.ChinesCloseRound ,ModelTypeId= modelTypeID , NameA="ياقة صيني مغلقة دائرية" , Name="Chines Close Round" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.ChinesCloseCut ,ModelTypeId= modelTypeID , NameA="ياقة صيني مغلقة بقصة" , Name="Chines Close Cut" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.OmaniCloseCut ,ModelTypeId= modelTypeID , NameA="ياقة عمانى " , Name="Omani CloseCut" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.collarTypesEnum.EgyptianCloseCut ,ModelTypeId= modelTypeID , NameA="ياقة مصري" , Name="Egyptian Close Cut" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },

            };
            await context.Set<TblModelTypeDetail>().AddRangeAsync(collarTypemodelTypeDetailsList.Where(m => !dbModelTypeDetailsSerials.Contains(m.Serial)));

            //sleeves
            modelTypeID = dbModelTypes.Single(x => x.Serial == ModelTypeDetailsStaticClass.SleeveTypeId).Id;
            var sleevesmodelTypeDetailsList = new List<TblModelTypeDetail>()
                {
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveSada ,ModelTypeId= modelTypeID , NameA="سادة" , Name="SleeveSada" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveKabakSadawithSlit ,ModelTypeId= modelTypeID , NameA="كُم كبك سادة بفتحة" , Name="Sleeve Kabak Sada with Slit" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveKabakwithSlitwithoutPleat ,ModelTypeId= modelTypeID , NameA="كُم كبك بفتحة بدون كسرة" , Name="Sleeve Kabak with Slit + without Pleat" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveKabakwithSlit1Pleat ,ModelTypeId= modelTypeID , NameA="كُم كبك بقتحة وكسرة" , Name="Sleeve Kabak with Slit + 1 Pleat" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveKabakwithSlit2Pleat ,ModelTypeId= modelTypeID , NameA="كُم كبك بفتحة وكسرتين" , Name="Sleeve Kabak with Slit + 2 Pleat" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveShirtwithoutPleat ,ModelTypeId= modelTypeID , NameA="كُم قميص بدون كسرة" , Name="Sleeve Shirt without Pleat" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveShirtwith1Pleat ,ModelTypeId= modelTypeID , NameA="كُم قميص بكسرة" , Name="Sleeve Shirt with 1 Pleat" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.SleeveTypesEnum.SleeveShirtwith2Pleat ,ModelTypeId= modelTypeID , NameA="كُم قميص بكسرتين" , Name="Sleeve Shirt with 2 Pleat" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },

            };
            await context.Set<TblModelTypeDetail>().AddRangeAsync(sleevesmodelTypeDetailsList.Where(m => !dbModelTypeDetailsSerials.Contains(m.Serial)));

            //TatreezType    
            modelTypeID = dbModelTypes.Single(x => x.Serial == ModelTypeDetailsStaticClass.TatreezTypeId).Id;
            var tatreezmodelTypeDetailsList = new List<TblModelTypeDetail>()
                {
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TatreezTypesEnum.NOTatreez ,ModelTypeId= modelTypeID , NameA="سادة" , Name="NO Tatreez" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TatreezTypesEnum.TatreesNumber303 ,ModelTypeId= modelTypeID , NameA="تطريز رقم 303" , Name="Tatrees Number 303" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },                   
                    new(){Serial=(int)ModelTypeDetailsStaticClass.TatreezTypesEnum.TatreesNumber105 ,ModelTypeId= modelTypeID , NameA="تطريز رقم 105" , Name="Tatrees Number 105" , IsActive=true,IsDeleted=false,CreationDate=DateTime.Now },
                  
            };
            await context.Set<TblModelTypeDetail>().AddRangeAsync(tatreezmodelTypeDetailsList.Where(m => !dbModelTypeDetailsSerials.Contains(m.Serial)));

        }




        private static async Task SeedAccounting(ERP_TestContext context)
        {
            #region CostCenter

            if (!context.CostCenters.Any())
            {
                var costCenter = new CostCenter()
                {
                    Id = 1,
                    ParentId = 0,
                    EnglishName = "Cost Centers",
                    ArabicName = " مراكز التكلفة ",
                    Description = " ",
                    HaveSub = true
                    ,
                    CostLevel = 0
                    ,
                    Active = true
                    ,
                    IsDeleted = false
                };
                context.CostCenters.Add(costCenter);
            }
            #endregion
            #region AccountGroup
            if (!context.AccountGroups.Any())
            {
                var jsontext = System.IO.File.ReadAllText(@"Jsons\AccountGroup.json");
                List<AccountGroup> accountGroupList =
                 JsonConvert.DeserializeObject<List<AccountGroup>>(
                   jsontext);
                context.AccountGroups.AddRange(accountGroupList);
            }
            #endregion

            #region AccountAnalysisType
            if (!context.AccountAnalysisTypes.Any())
            {
                await ReadigFromJson<AccountAnalysisType>(context, "AccountAnalysisType");
            }
            #endregion

            #region AccountCloseType
            if (!context.AccountCloseTypes.Any())
            {
                await ReadigFromJson<AccountCloseType>(context, "AccountCloseType");
            }
            #endregion
            #region AccountType
            if (!context.AccountTypes.Any())
            {
                await ReadigFromJson<AccountType>(context, "AccountType");
            }
            #endregion

            #region TblAccount
            if (!context.TblAccounts.Any())
            {
                await ReadigFromJson<TblAccount>(context, "TblAccount");
            }
            #endregion

            #region tblJournalType
            if (!context.TblJournalTypes.Any())
            {
                await ReadigFromJson<TblJournalType>(context, "TblJournalType");
            }
            #endregion

            #region TblAccSystem
            if (!context.TblAccSystems.Any())
            {
                await ReadigFromJson<TblAccSystem>(context, "TblAccSystem");
            }
            #endregion
        }


        private static async Task ReadigFromJson<T>(ERP_TestContext context, string jsonName) where T : class
        {
            var jsontext = System.IO.File.ReadAllText($"Jsons\\{jsonName}.json");
            List<T> listData =
             JsonConvert.DeserializeObject<List<T>>(
               jsontext);
            DbSet<T> _dbSet =  context.Set<T>();
            await _dbSet.AddRangeAsync(listData);
        }
    }
}
