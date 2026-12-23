 
update Claim set ein=ltrim(rtrim(ein)) + ltrim(rtrim(lob)) where tpaid='GDI' and CarrierId = 'Anthem' and ein like 'NH3003%'
update Client set CarrierId='AnthemWithSG' where tpaid='GDI' and CarrierId = 'Anthem' and ein like 'NH3003%'
update Claim set CarrierId='AnthemWithSG' where tpaid='GDI' and CarrierId = 'Anthem' and ein like 'NH3003%'


update CarrierTrail set CarrierId='AnthemWithSG'  where tpaid='GDI' and CarrierId = 'AnthemMCULIT'
update Client set CarrierId='AnthemWithSG'  where tpaid='GDI' and CarrierId = 'AnthemMCULIT'
update Claim set CarrierId='AnthemWithSG' where tpaid='GDI' and CarrierId = 'AnthemMCULIT'
