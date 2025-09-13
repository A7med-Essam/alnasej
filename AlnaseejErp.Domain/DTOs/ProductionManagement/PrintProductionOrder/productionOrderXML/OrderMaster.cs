using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace AlnaseejErp.Domain.DTOs.ProductionManagement.PrintProductionOrder.productionOrderXML
{
    [XmlRoot(ElementName = "Item")]
    public class Item
    {

        [XmlAttribute(AttributeName = "Number")]
        public long Number { get; set; }

        [XmlAttribute(AttributeName = "Quantity")]
        public float Quantity { get; set; }
    }


    [XmlRoot(ElementName = "Fabric")]
    public class Fabric
    {

        [XmlAttribute(AttributeName = "Number")]
        public long Number { get; set; }

        [XmlAttribute(AttributeName = "Color")]
        public string Color { get; set; }

        [XmlAttribute(AttributeName = "Width")]
        public double Width { get; set; }
    }


    //Details and master 
    [XmlRoot(ElementName = "Variation")]
    public class Variation
    {

        [XmlAttribute(AttributeName = "Name")]
        public string Name { get; set; }
    }
    [XmlRoot(ElementName = "Variations")]
    public class Variations
    {
        public Variations()
        {
            VariationDtls = new List<Variation>();
        }

        [XmlElement(ElementName = "Variation")]
        public List<Variation> VariationDtls { get; set; }
    }


    //Details and master 
    [XmlRoot(ElementName = "Program")]
    public class Program
    {

        [XmlAttribute(AttributeName = "VariationName")]
        public string VariationName { get; set; }

        [XmlAttribute(AttributeName = "Type")]
        public string Type { get; set; }

        [XmlAttribute(AttributeName = "Value")]
        public double Value { get; set; }
    }
    [XmlRoot(ElementName = "Programs")]
    public class Programs
    {
        public Programs()
        {
            ProgramDtls = new List<Program>();
        }

        [XmlElement(ElementName = "Program")]
        public List<Program> ProgramDtls { get; set; }
    }


    //Details and master 
    [XmlRoot(ElementName = "Type")]
    public class Type
    {
        [XmlAttribute(AttributeName = "Abbreviation")]
        public string Abbreviation { get; set; }

        [XmlAttribute(AttributeName = "Name")]
        public string Name { get; set; }

        [XmlAttribute(AttributeName = "Value")]
        public double Value { get; set; }
    }
    [XmlRoot(ElementName = "Measurement")]
    public class Measurements
    {
        public Measurements()
        {
            TypeDls = new List<Type>();
        }
        [XmlAttribute(AttributeName = "Basic-Size")]
        public string BasicSize { get; set; }

        [XmlAttribute(AttributeName = "Measurement-Table-Name")]
        public string MeasurementTableName { get; set; }

        [XmlElement(ElementName = "Type")]
        public List<Type> TypeDls { get; set; }

    }


    //Details and master 
    [XmlRoot(ElementName = "Order")]
    public class Order
    {
        public Order()
        {
            Item = new Item();
            Fabric = new Fabric();
            Variations = new Variations();
            Programs = new Programs();
            Measurements = new Measurements();
        }
        [XmlElement(ElementName = "Item")]
        public Item Item { get; set; }

        [XmlElement(ElementName = "Fabric")]
        public Fabric Fabric { get; set; }

        [XmlElement(ElementName = "Variations")]
        public Variations Variations { get; set; }

        [XmlElement(ElementName = "Programs")]
        public Programs Programs { get; set; }

        [XmlElement(ElementName = "Measurement")]
        public Measurements Measurements { get; set; }

        [XmlAttribute(AttributeName = "Number")]
        public string Number { get; set; }

        [XmlAttribute(AttributeName = "Order-Date")]
        public string OrderDate { get; set; }
    }
    [XmlRoot(ElementName = "Orders")]
    public class Orders
    {

        [XmlElement(ElementName = "Order")]
        public Order Order { get; set; }
    }



    [XmlRoot(ElementName = "Remarks")]
    public class Remarks
    {

    }

    [XmlRoot(ElementName = "OrderMaster")]
    public class OrderMaster
    {
        public OrderMaster()
        {
            this._namespaces = new XmlSerializerNamespaces(new XmlQualifiedName[]
                   {
                       new XmlQualifiedName(string.Empty, "urn:Default Namespace") // Default Namespace
                   });

        }

        [XmlAttribute(AttributeName = "Number")]
        public string Number { get; set; }

        [XmlAttribute(AttributeName = "Reseller")]
        public int Reseller { get; set; }

        [XmlAttribute(AttributeName = "Reference")]
        public string Reference { get; set; }

        [XmlAttribute(AttributeName = "Order-Date")]
        public string OrderDate { get; set; }

        [XmlElement(ElementName = "Remarks")]
        public Remarks Remarks { get; set; }

        [XmlElement(ElementName = "Orders")]
        public Orders Orders { get; set; }


        [XmlNamespaceDeclarations]
        public XmlSerializerNamespaces Namespaces
        {
            get { return this._namespaces; }
        }
        private XmlSerializerNamespaces _namespaces;

    }


}



