#include "../src/global_event.h"
#include <iostream>
#include <stdexcept>
static void Check(bool v,const char* message){if(!v)throw std::runtime_error(message);}
int main(){
 try{
  GlobalEventDefinition e;e.type=7;e.num=3;
  std::uint32_t p=0;
  Check(GlobalEventRules::Advance(e,p,1,0)&&p==1,"single successful strengthen");
  Check(!GlobalEventRules::Advance(e,p,1,8)&&p==1,"wrong target filter");
  Check(GlobalEventRules::Advance(e,p,2,0)&&p==3,"batch actual successes complete three");
  Check(!GlobalEventRules::Advance(e,p,-1,0)&&p==3,"negative delta rejected");
  e.type=40;e.num=1;e.param1=10006;p=0;
  Check(!GlobalEventRules::Advance(e,p,1,10005)&&p==0,"wrong boss cannot complete");
  Check(GlobalEventRules::Advance(e,p,1,10006)&&p==1,"specified boss completes");
  e.type=34;e.num=2;e.param1=4;p=0;
  Check(!GlobalEventRules::Advance(e,p,1,3)&&p==0,"quality filter lower bound");
  Check(GlobalEventRules::Advance(e,p,2,5)&&p==2,"quality threshold includes higher quality");
  e.type=30;e.num=2;e.param1=0;p=0;
  Check(GlobalEventRules::Advance(e,p,2,0)&&p==2,"realm is a current value");
  Check(!GlobalEventRules::Advance(e,p,1,0)&&p==2,"older snapshot does not roll progress back");
  e.type=9999;p=0;
  Check(!GlobalEventRules::Advance(e,p,1,0)&&p==0,"unimplemented task event fails closed");
  e.type=1009;e.num=1;p=0;
  Check(GlobalEventRules::Supported(e.type)&&!GlobalEventRules::Advance(e,p,1,10),"task completion requires authoritative state");
  Check(GlobalEventRules::Advance(e,p,1,10,true,1)&&p==1,"completed task state advances condition");
  e.type=7;e.num=3;p=UINT32_MAX-1;
  Check(GlobalEventRules::Advance(e,p,5,0)&&p==UINT32_MAX,"counter overflow cannot wrap");
  e.type=GardenPlant;e.num=2;e.param1=42;p=0;
  Check(GlobalEventRules::Supported(e.type),"garden event type supported");
  Check(!GlobalEventRules::Advance(e,p,1,41)&&p==0,"other crop does not advance task");
  Check(GlobalEventRules::Advance(e,p,1,42)&&p==1,"matching crop advances task");
  e.param1=0;
  Check(GlobalEventRules::Advance(e,p,1,77)&&p==2,"zero parameter accepts any crop");
  e.type=AlchemyConsume;e.num=5;p=0;
  Check(GlobalEventRules::Advance(e,p,3,123)&&p==3,"actual consumed quantity advances task");
  Check(!GlobalEventRules::Advance(e,p,-1,123)&&p==3,"negative quantity rejected");
  e.type=FishCollect;e.num=4;e.param1=580;p=0;
  Check(GlobalEventRules::Advance(e,p,3,580)&&p==3,"fish collection counts quantity");
  Check(!GlobalEventRules::Advance(e,p,1,581)&&p==3,"other fish does not advance filtered collection");
  e.type=AnswerCorrect;e.param1=0;p=0;
  Check(GlobalEventRules::Supported(e.type)&&GlobalEventRules::Advance(e,p,1,0)&&p==1,"correct quiz answer advances once");
  e.type=MoneyTreeShake;e.param1=2;p=0;
  Check(!GlobalEventRules::Advance(e,p,1,1)&&p==0,"money tree mode filter rejects other mode");
  Check(GlobalEventRules::Advance(e,p,1,2)&&p==1,"money tree matching mode advances");
  for(auto type:{1012,1013,1014}){
   e.type=type;e.num=1;p=0;
   Check(GlobalEventRules::Supported(type)&&!GlobalEventRules::Advance(e,p,1,0),"current state must be authoritative");
   Check(GlobalEventRules::Advance(e,p,1,0,true,1)&&p==1,"current state can satisfy a condition");
  }
  e.type=HeroLevelGain;e.param1=57;p=0;
  Check(!GlobalEventRules::Advance(e,p,2,58)&&p==0,"other hero does not satisfy level condition");
  Check(GlobalEventRules::Advance(e,p,2,57)&&p==2,"hero level condition counts actual levels");
  std::cout<<"global event rules: 33 assertions passed"<<std::endl;return 0;
 }catch(const std::exception& e){std::cerr<<e.what()<<std::endl;return 1;}
}
