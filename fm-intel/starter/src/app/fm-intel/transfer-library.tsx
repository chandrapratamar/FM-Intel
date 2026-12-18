import { createContext, useContext } from "react";
import { createLibrary, defineComponent } from "@openuidev/react-lang";
import { recruitmentDefinition } from "@/lib/fm-intel/transfer-contract";
import styles from "./transfer.module.css";

export const TransferProfileAction = createContext<((index: number) => void) | null>(null);

const RecruitmentPlan = defineComponent({
  ...recruitmentDefinition,
  props: recruitmentDefinition.props.partial(),
  component: function Plan({ props }) {
    const choose = useContext(TransferProfileAction);
    return <section className={styles.brief}>
      <h3>Recruitment priorities</h3>
      {props.summary && <p>{props.summary}</p>}
      {!!props.profiles?.length && <div className={styles.profiles}>
        {props.profiles.map((profile, index) => <article key={index}>
          <h4><span className={styles.position}>{profile.position}</span> {profile.role}</h4>
          <p>{profile.need}</p>
          <ul className={styles.attributes}>{profile.keyAttributes.map((attribute) => <li key={attribute}>{attribute}</li>)}</ul>
          {profile.preference && <p className={styles.muted}>{profile.preference}</p>}
          {choose && <button type="button" onClick={() => choose(index)}>Find Suitable Players</button>}
        </article>)}
      </div>}
    </section>;
  },
});

export const recruitmentLibrary = createLibrary({ root: recruitmentDefinition.name, components: [RecruitmentPlan] });

