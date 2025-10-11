using System;
using System.Collections.Generic;

[Serializable]
public class RemoteCatalog
{
    public string CatalogName;
    public string CatalogPath;
}

[Serializable]
public class RemoteCatalogGroup
{
    public string platform;
    public List<RemoteCatalog> remoteCatalogs;
}