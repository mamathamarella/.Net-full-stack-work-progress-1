class College{
    public name?:string;
    public location?:string;
    public constructor(name:string,location:string){
        this.name=name;
        this.location=location;
    
    }
  public  getLocation(): string | undefined{
    return this.location;

    }
}
let c1=new College("SRGEC","Gudlavalleru");
console.log(c1.getLocation());