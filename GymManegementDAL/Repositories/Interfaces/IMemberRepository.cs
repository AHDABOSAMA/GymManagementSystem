using GymManegementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementDAL.Repositories.Interfaces
{
    internal interface IMemberRepository
    {
        //Getall
        IEnumerable<Member> GetAll();
        //GetById
        Member? GetById(int Id);
        //Add
        int Add(Member member);
        //Update
        int Update(Member member);
        //Delete
        int Delete(int Id);
    }
}
